using EduGrade.Application.Common.Results;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using EduGrade.Application.DTOs.Auth;
using EduGrade.Application.Interfaces;
using EduGrade.Domain.Entities;
using EduGrade.Infrastructure.Persistence.Context;

namespace EduGrade.Infrastructure.Identity
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthService(
            UserManager<ApplicationUser> userManager,
            ApplicationDbContext context,
            IConfiguration configuration)
        {
            _userManager = userManager;
            _context = context;
            _configuration = configuration;
        }

        public async Task<IDataResult<LoginResponseDto>> LoginAsync(LoginRequestDto request)
        {
            // Find user by UserName or Email
            var user = await _userManager.FindByNameAsync(request.Username) 
                       ?? await _userManager.FindByEmailAsync(request.Username);

            if (user == null) return new ErrorDataResult<LoginResponseDto>("Invalid credentials or user not found");

            var passwordValid = await _userManager.CheckPasswordAsync(user, request.Password);
            if (!passwordValid) return new ErrorDataResult<LoginResponseDto>("Invalid credentials or user not found");

            // Get custom roles and claims
            var userRoles = await _context.CustomUserRoles
                .Where(x => x.UserId == user.Id)
                .Include(x => x.Role)
                .ThenInclude(r => r.RoleClaims)
                .ThenInclude(rc => rc.Claim)
                .ToListAsync();

            var roleNames = userRoles.Select(x => x.Role.Name).ToList();
            var claims = userRoles
                .SelectMany(x => x.Role.RoleClaims)
                .Select(x => x.Claim.Code)
                .Distinct()
                .ToList();

            // Generate JWT Token
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_configuration["JwtSettings:Secret"] ?? "SuperSecretKeyThatIsAtLeast32BytesLong!");
            
            var claimsList = new List<System.Security.Claims.Claim>
            {
                new System.Security.Claims.Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new System.Security.Claims.Claim(ClaimTypes.Name, user.UserName ?? string.Empty),
                new System.Security.Claims.Claim(ClaimTypes.Email, user.Email ?? string.Empty),
            };

            // Add role claims
            foreach (var role in roleNames)
            {
                claimsList.Add(new System.Security.Claims.Claim(ClaimTypes.Role, role));
            }

            // Add permission claims
            foreach (var permission in claims)
            {
                claimsList.Add(new System.Security.Claims.Claim("permission", permission));
            }

            int? studentNumber = null;
            if (roleNames.Contains("Student"))
            {
                var student = await _context.Students.FirstOrDefaultAsync(s => s.ApplicationUserId == user.Id);
                if (student != null)
                {
                    studentNumber = student.Number;
                }
            }

            if (studentNumber.HasValue)
            {
                claimsList.Add(new System.Security.Claims.Claim("studentNumber", studentNumber.Value.ToString()));
            }

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claimsList),
                Expires = DateTime.UtcNow.AddMinutes(double.Parse(_configuration["JwtSettings:ExpiryInMinutes"] ?? "60")),
                Issuer = _configuration["JwtSettings:Issuer"],
                Audience = _configuration["JwtSettings:Audience"],
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            var tokenString = tokenHandler.WriteToken(token);

            // Generate Refresh Token
            var refreshToken = GenerateRefreshToken();
            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
            await _userManager.UpdateAsync(user);

            var primaryRole = roleNames.FirstOrDefault() ?? "Student";

            return new SuccessDataResult<LoginResponseDto>(new LoginResponseDto
            {
                Token = tokenString,
                RefreshToken = refreshToken,
                Username = user.UserName ?? string.Empty,
                Email = user.Email ?? string.Empty,
                FirstName = user.FirstName ?? string.Empty,
                LastName = user.LastName ?? string.Empty,
                Role = primaryRole,
                StudentNumber = studentNumber
            });
        }

        private string GenerateRefreshToken()
        {
            var randomNumber = new byte[32];
            using (var rng = System.Security.Cryptography.RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomNumber);
                return Convert.ToBase64String(randomNumber);
            }
        }

        public async Task<IDataResult<LoginResponseDto>> RefreshTokenAsync(RefreshTokenRequestDto request)
        {
            var principal = GetPrincipalFromExpiredToken(request.AccessToken);
            if (principal == null) return new ErrorDataResult<LoginResponseDto>("Invalid access token or refresh token");

            var username = principal.Identity?.Name;
            var user = await _userManager.FindByNameAsync(username ?? "");

            if (user == null || user.RefreshToken != request.RefreshToken || user.RefreshTokenExpiryTime <= DateTime.UtcNow)
                return new ErrorDataResult<LoginResponseDto>("Invalid access token or refresh token");

            // Get custom roles and claims
            var userRoles = await _context.CustomUserRoles
                .Where(x => x.UserId == user.Id)
                .Include(x => x.Role)
                .ThenInclude(r => r.RoleClaims)
                .ThenInclude(rc => rc.Claim)
                .ToListAsync();

            var roleNames = userRoles.Select(x => x.Role.Name).ToList();

            var newAccessToken = GenerateAccessToken(principal.Claims);
            var newRefreshToken = GenerateRefreshToken();

            user.RefreshToken = newRefreshToken;
            await _userManager.UpdateAsync(user);

            var primaryRole = roleNames.FirstOrDefault() ?? "Student";

            int? studentNumber = null;
            if (roleNames.Contains("Student"))
            {
                var student = await _context.Students.FirstOrDefaultAsync(s => s.ApplicationUserId == user.Id);
                if (student != null)
                {
                    studentNumber = student.Number;
                }
            }

            return new SuccessDataResult<LoginResponseDto>(new LoginResponseDto
            {
                Token = newAccessToken,
                RefreshToken = newRefreshToken,
                Username = user.UserName ?? string.Empty,
                Email = user.Email ?? string.Empty,
                FirstName = user.FirstName ?? string.Empty,
                LastName = user.LastName ?? string.Empty,
                Role = primaryRole,
                StudentNumber = studentNumber
            });
        }

        private string GenerateAccessToken(IEnumerable<System.Security.Claims.Claim> claims)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_configuration["JwtSettings:Secret"] ?? "SuperSecretKeyThatIsAtLeast32BytesLong!");

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(double.Parse(_configuration["JwtSettings:ExpiryInMinutes"] ?? "60")),
                Issuer = _configuration["JwtSettings:Issuer"],
                Audience = _configuration["JwtSettings:Audience"],
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        private ClaimsPrincipal? GetPrincipalFromExpiredToken(string token)
        {
            var tokenValidationParameters = new TokenValidationParameters
            {
                ValidateAudience = true,
                ValidateIssuer = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = _configuration["JwtSettings:Issuer"],
                ValidAudience = _configuration["JwtSettings:Audience"],
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JwtSettings:Secret"] ?? "SuperSecretKeyThatIsAtLeast32BytesLong!")),
                ValidateLifetime = false // Here we are saying that we don't care about the token's expiration date
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out SecurityToken securityToken);
            if (securityToken is not JwtSecurityToken jwtSecurityToken || !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
                throw new SecurityTokenException("Invalid token");

            return principal;
        }

        public async Task<IDataResult<UserProfileDto>> GetProfileAsync(int userId)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null) return new ErrorDataResult<UserProfileDto>("Invalid credentials or user not found");

            var userRoles = await _context.CustomUserRoles
                .Where(x => x.UserId == user.Id)
                .Include(x => x.Role)
                .ToListAsync();

            var roleNames = userRoles.Select(x => x.Role.Name).ToList();
            var primaryRole = roleNames.FirstOrDefault() ?? "Student";

            int? studentNumber = null;
            if (roleNames.Contains("Student"))
            {
                var student = await _context.Students.FirstOrDefaultAsync(s => s.ApplicationUserId == user.Id);
                if (student != null)
                {
                    studentNumber = student.Number;
                }
            }

            return new SuccessDataResult<UserProfileDto>(new UserProfileDto
            {
                Username = user.UserName ?? string.Empty,
                Email = user.Email ?? string.Empty,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Role = primaryRole,
                StudentNumber = studentNumber
            });
        }

        public async Task<IResult> UpdateProfileAsync(int userId, UpdateProfileDto request)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null) return new ErrorResult("User not found");

            if (!string.IsNullOrWhiteSpace(request.NewPassword))
            {
                if (string.IsNullOrWhiteSpace(request.CurrentPassword))
                {
                    return new ErrorResult("Operation failed.");
                }

                var changePasswordResult = await _userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);
                if (!changePasswordResult.Succeeded)
                {
                    return new ErrorResult("Operation failed.");
                }
            }

            user.FirstName = request.FirstName;
            user.LastName = request.LastName;

            var updateResult = await _userManager.UpdateAsync(user);
            if (!updateResult.Succeeded) return new ErrorResult("Failed to update profile.");

            await _context.SaveChangesAsync();
            return new SuccessResult("Profil ba�ar�yla g�ncellendi.");
        }

        public async Task<IResult> RegisterAsync(RegisterRequestDto request)
        {
            var roleName = request.Role;
            var customRole = await _context.CustomRoles.FirstOrDefaultAsync(x => x.Name == roleName);
            if (customRole == null) return new ErrorResult("Role not found");
            var existingUser = await _userManager.FindByNameAsync(request.Username)
                               ?? (request.Email != null ? await _userManager.FindByEmailAsync(request.Email) : null);

            if (existingUser != null) return new ErrorResult("User already exists");

            var user = new ApplicationUser
            {
                UserName = request.Username,
                Email = request.Email,
                FirstName = request.FirstName,
                LastName = request.LastName
            };

            if (roleName.Equals("Teacher", StringComparison.OrdinalIgnoreCase))
            {
                if (string.IsNullOrWhiteSpace(request.Email)) return new ErrorResult("Operation failed.");
                user.UserName = request.Email;
            }

            if (roleName.Equals("Student", StringComparison.OrdinalIgnoreCase))
            {
                if (!request.StudentNumber.HasValue) return new ErrorResult("Operation failed.");
                user.UserName = request.StudentNumber.Value.ToString();
            }

            var result = await _userManager.CreateAsync(user, request.Password);
            if (!result.Succeeded) return new ErrorResult("Failed to create user");

            var userRole = new UserRole
            {
                UserId = user.Id,
                RoleId = customRole.Id
            };
            await _context.CustomUserRoles.AddAsync(userRole);

            if (roleName.Equals("Teacher", StringComparison.OrdinalIgnoreCase))
            {
                var teacher = new Teacher
                {
                    Email = request.Email ?? string.Empty,
                    ApplicationUserId = user.Id
                };
                await _context.Teachers.AddAsync(teacher);
            }

            if (roleName.Equals("Student", StringComparison.OrdinalIgnoreCase))
            {
                var student = new Student
                {
                    Number = request.StudentNumber!.Value,
                    Grade = 10,
                    ApplicationUserId = user.Id
                };
                await _context.Students.AddAsync(student);
            }

            await _context.SaveChangesAsync();
            return new SuccessResult("Profil ba�ar�yla g�ncellendi.");
        }

        public async Task SeedDefaultDataAsync()
        {
            var defaultClaims = new List<Domain.Entities.Claim>
            {
                new Domain.Entities.Claim { Name = "Create Lesson", Code = "Lesson.Create" },
                new Domain.Entities.Claim { Name = "Update Lesson", Code = "Lesson.Update" },
                new Domain.Entities.Claim { Name = "Delete Lesson", Code = "Lesson.Delete" },
                new Domain.Entities.Claim { Name = "View Lesson", Code = "Lesson.View" },
                
                new Domain.Entities.Claim { Name = "Create Student", Code = "Student.Create" },
                new Domain.Entities.Claim { Name = "Update Student", Code = "Student.Update" },
                new Domain.Entities.Claim { Name = "Delete Student", Code = "Student.Delete" },
                new Domain.Entities.Claim { Name = "View Student", Code = "Student.View" },
                
                new Domain.Entities.Claim { Name = "Create Exam", Code = "Exam.Create" },
                new Domain.Entities.Claim { Name = "Update Exam", Code = "Exam.Update" },
                new Domain.Entities.Claim { Name = "Delete Exam", Code = "Exam.Delete" },
                new Domain.Entities.Claim { Name = "View Exam", Code = "Exam.View" },

                new Domain.Entities.Claim { Name = "Create Teacher", Code = "Teacher.Create" },
                new Domain.Entities.Claim { Name = "Update Teacher", Code = "Teacher.Update" },
                new Domain.Entities.Claim { Name = "Delete Teacher", Code = "Teacher.Delete" },
                new Domain.Entities.Claim { Name = "View Teacher", Code = "Teacher.View" },
                
                new Domain.Entities.Claim { Name = "View System Logs", Code = "Logs.View" }
            };

            foreach (var claim in defaultClaims)
            {
                if (!await _context.CustomClaims.AnyAsync(c => c.Code == claim.Code))
                {
                    await _context.CustomClaims.AddAsync(claim);
                }
            }
            await _context.SaveChangesAsync();

            // Retrieve claims
            var dbClaims = await _context.CustomClaims.ToListAsync();

            // Seed Custom Roles and assign claims
            var roles = new[] { "Admin", "Teacher", "Student" };
            foreach (var roleName in roles)
            {
                var role = await _context.CustomRoles.FirstOrDefaultAsync(r => r.Name == roleName);
                if (role == null)
                {
                    role = new Role { Name = roleName };
                    await _context.CustomRoles.AddAsync(role);
                    await _context.SaveChangesAsync();
                }

                // Map claims to role
                var claimCodesToAssign = new List<string>();
                if (roleName == "Admin")
                {
                    // Admin gets all claims
                    claimCodesToAssign = dbClaims.Select(c => c.Code).ToList();
                }
                else if (roleName == "Teacher")
                {
                    // Teacher gets lesson CRUD (own), student view, exam CRUD, teacher view
                    claimCodesToAssign = new List<string>
                    {
                        "Lesson.Create", "Lesson.Update", "Lesson.View",
                        "Student.View",
                        "Exam.Create", "Exam.Update", "Exam.Delete", "Exam.View",
                        "Teacher.View"
                    };
                }
                else if (roleName == "Student")
                {
                    // Student gets lesson view, exam view
                    claimCodesToAssign = new List<string> { "Lesson.View", "Exam.View" };
                }

                foreach (var code in claimCodesToAssign)
                {
                    var claim = dbClaims.First(c => c.Code == code);
                    var exists = await _context.CustomRoleClaims.AnyAsync(rc => rc.RoleId == role.Id && rc.ClaimId == claim.Id);
                    if (!exists)
                    {
                        await _context.CustomRoleClaims.AddAsync(new RoleClaim { RoleId = role.Id, ClaimId = claim.Id });
                    }
                }
            }
            await _context.SaveChangesAsync();

            // Seed Default Admin User
            var adminUser = await _userManager.FindByNameAsync("admin");
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = "admin",
                    Email = "admin@edugrade.com",
                    FirstName = "Sistem",
                    LastName = "Administrator",
                    EmailConfirmed = true
                };

                var createAdminResult = await _userManager.CreateAsync(adminUser, "Admin123!");
                if (createAdminResult.Succeeded)
                {
                    var adminRole = await _context.CustomRoles.FirstAsync(r => r.Name == "Admin");
                    var userRole = new UserRole { UserId = adminUser.Id, RoleId = adminRole.Id };
                    await _context.CustomUserRoles.AddAsync(userRole);
                    await _context.SaveChangesAsync();
                }
            }

            // Seed Sample Teachers
            if (!await _context.Teachers.AnyAsync())
            {
                var sampleTeachers = new[]
                {
                    new { FirstName = "Aynur",    LastName = "Əliyeva",    Email = "aynur.aliyeva@edugrade.com" },
                    new { FirstName = "Kamran",   LastName = "Həsənov",    Email = "kamran.hasanov@edugrade.com" },
                    new { FirstName = "Könül",    LastName = "Məmmədova",  Email = "konul.mammadova@edugrade.com" },
                    new { FirstName = "Rauf",     LastName = "İsmayılov",  Email = "rauf.ismayilov@edugrade.com" },
                    new { FirstName = "Sevinc",   LastName = "Quliyeva",   Email = "sevinc.quliyeva@edugrade.com" },
                };

                var teacherRole = await _context.CustomRoles.FirstAsync(r => r.Name == "Teacher");

                foreach (var tInfo in sampleTeachers)
                {
                    var user = new ApplicationUser
                    {
                        UserName = tInfo.Email,
                        Email = tInfo.Email,
                        FirstName = tInfo.FirstName,
                        LastName = tInfo.LastName,
                        EmailConfirmed = true
                    };
                    var createUserResult = await _userManager.CreateAsync(user, "Password123!");
                    if (createUserResult.Succeeded)
                    {
                        var userRole = new UserRole { UserId = user.Id, RoleId = teacherRole.Id };
                        await _context.CustomUserRoles.AddAsync(userRole);
                        
                        var teacher = new Teacher
                        {
                            Email = tInfo.Email,
                            ApplicationUserId = user.Id
                        };
                        await _context.Teachers.AddAsync(teacher);
                    }
                }
                await _context.SaveChangesAsync();
            }
            else
            {
                // Fix existing teachers who don't have ApplicationUserId
                var teachersWithoutUser = await _context.Teachers.Where(t => t.ApplicationUserId == null).ToListAsync();
                if (teachersWithoutUser.Any())
                {
                    var teacherRole = await _context.CustomRoles.FirstAsync(r => r.Name == "Teacher");
                    foreach (var teacher in teachersWithoutUser)
                    {
                        var user = await _userManager.FindByEmailAsync(teacher.Email) ?? await _userManager.FindByNameAsync(teacher.Email);
                        if (user == null)
                        {
                            var parts = teacher.Email.Split('@')[0].Split('.');
                            var firstName = parts.Length > 0 ? char.ToUpper(parts[0][0]) + parts[0].Substring(1) : "Teacher";
                            var lastName = parts.Length > 1 ? char.ToUpper(parts[1][0]) + parts[1].Substring(1) : "User";

                            user = new ApplicationUser
                            {
                                UserName = teacher.Email,
                                Email = teacher.Email,
                                FirstName = firstName,
                                LastName = lastName,
                                EmailConfirmed = true
                            };
                            var createUserResult = await _userManager.CreateAsync(user, "Password123!");
                            if (createUserResult.Succeeded)
                            {
                                var userRole = new UserRole { UserId = user.Id, RoleId = teacherRole.Id };
                                await _context.CustomUserRoles.AddAsync(userRole);
                            }
                        }
                        teacher.ApplicationUserId = user.Id;
                        _context.Teachers.Update(teacher);
                    }
                    await _context.SaveChangesAsync();
                }
            }

            // Seed Sample Students
            if (!await _context.Students.AnyAsync())
            {
                var sampleStudents = new[]
                {
                    new { Number = 10001, FirstName = "Əli",      LastName = "Hüseynov",   Grade = (short)9 },
                    new { Number = 10002, FirstName = "Leyla",    LastName = "Babayeva",   Grade = (short)9 },
                    new { Number = 10003, FirstName = "Murad",    LastName = "Əsgərov",    Grade = (short)10 },
                    new { Number = 10004, FirstName = "Nigar",    LastName = "Rzayeva",    Grade = (short)10 },
                    new { Number = 10005, FirstName = "Orxan",    LastName = "Nəsirov",    Grade = (short)11 },
                    new { Number = 10006, FirstName = "Şəbnəm",   LastName = "Qəhrəmanova", Grade = (short)11 },
                    new { Number = 10007, FirstName = "Tural",    LastName = "Abbasov",    Grade = (short)9 },
                    new { Number = 10008, FirstName = "Gülnar",   LastName = "Məlikova",   Grade = (short)10 },
                    new { Number = 10009, FirstName = "Fərid",    LastName = "Cəfərov",    Grade = (short)11 },
                    new { Number = 10010, FirstName = "Xədicə",   LastName = "Sultanova",  Grade = (short)9 },
                };

                var studentRole = await _context.CustomRoles.FirstAsync(r => r.Name == "Student");

                foreach (var sInfo in sampleStudents)
                {
                    var user = new ApplicationUser
                    {
                        UserName = sInfo.Number.ToString(),
                        Email = $"{sInfo.Number}@edugrade.com",
                        FirstName = sInfo.FirstName,
                        LastName = sInfo.LastName,
                        EmailConfirmed = true
                    };
                    var createUserResult = await _userManager.CreateAsync(user, "Password123!");
                    if (createUserResult.Succeeded)
                    {
                        var userRole = new UserRole { UserId = user.Id, RoleId = studentRole.Id };
                        await _context.CustomUserRoles.AddAsync(userRole);
                        
                        var student = new Student
                        {
                            Number = sInfo.Number,
                            Grade = sInfo.Grade,
                            ApplicationUserId = user.Id
                        };
                        await _context.Students.AddAsync(student);
                    }
                }
                await _context.SaveChangesAsync();
            }
            else
            {
                // Fix existing students who don't have ApplicationUserId
                var studentsWithoutUser = await _context.Students.Where(s => s.ApplicationUserId == null).ToListAsync();
                if (studentsWithoutUser.Any())
                {
                    var studentRole = await _context.CustomRoles.FirstAsync(r => r.Name == "Student");
                    foreach (var student in studentsWithoutUser)
                    {
                        var username = student.Number.ToString();
                        var user = await _userManager.FindByNameAsync(username);
                        if (user == null)
                        {
                            user = new ApplicationUser
                            {
                                UserName = username,
                                Email = $"{student.Number}@edugrade.com",
                                FirstName = "Tələbə",
                                LastName = student.Number.ToString(),
                                EmailConfirmed = true
                            };
                            var createUserResult = await _userManager.CreateAsync(user, "Password123!");
                            if (createUserResult.Succeeded)
                            {
                                var userRole = new UserRole { UserId = user.Id, RoleId = studentRole.Id };
                                await _context.CustomUserRoles.AddAsync(userRole);
                            }
                        }
                        student.ApplicationUserId = user.Id;
                        _context.Students.Update(student);
                    }
                    await _context.SaveChangesAsync();
                }
            }

            // Seed Sample Lessons
            if (!await _context.Lessons.AnyAsync())
            {
                var teachers = await _context.Teachers.Include(t => t.ApplicationUser).ToListAsync();
                var sampleLessons = new List<Lesson>
                {
                    new Lesson { Code = "RYZ",  Name = "Riyaziyyat",          Grade = 9,  TeacherId = teachers[0].Id, TeacherFirstName = teachers[0].ApplicationUser?.FirstName ?? "Aynur", TeacherLastName = teachers[0].ApplicationUser?.LastName ?? "Əliyeva" },
                    new Lesson { Code = "FİZ",  Name = "Fizika",              Grade = 9,  TeacherId = teachers[1].Id, TeacherFirstName = teachers[1].ApplicationUser?.FirstName ?? "Kamran", TeacherLastName = teachers[1].ApplicationUser?.LastName ?? "Həsənov" },
                    new Lesson { Code = "KİM",  Name = "Kimya",               Grade = 10, TeacherId = teachers[2].Id, TeacherFirstName = teachers[2].ApplicationUser?.FirstName ?? "Könül", TeacherLastName = teachers[2].ApplicationUser?.LastName ?? "Məmmədova" },
                    new Lesson { Code = "BİO",  Name = "Biologiya",           Grade = 10, TeacherId = teachers[3].Id, TeacherFirstName = teachers[3].ApplicationUser?.FirstName ?? "Rauf", TeacherLastName = teachers[3].ApplicationUser?.LastName ?? "İsmayılov" },
                    new Lesson { Code = "TAR",  Name = "Tarix",               Grade = 11, TeacherId = teachers[4].Id, TeacherFirstName = teachers[4].ApplicationUser?.FirstName ?? "Sevinc", TeacherLastName = teachers[4].ApplicationUser?.LastName ?? "Quliyeva" },
                    new Lesson { Code = "AZR",  Name = "Azərbaycan dili",     Grade = 9,  TeacherId = teachers[0].Id, TeacherFirstName = teachers[0].ApplicationUser?.FirstName ?? "Aynur", TeacherLastName = teachers[0].ApplicationUser?.LastName ?? "Əliyeva" },
                    new Lesson { Code = "ƏDB",  Name = "Ədəbiyyat",           Grade = 10, TeacherId = teachers[1].Id, TeacherFirstName = teachers[1].ApplicationUser?.FirstName ?? "Kamran", TeacherLastName = teachers[1].ApplicationUser?.LastName ?? "Həsənov" },
                    new Lesson { Code = "COĞ",  Name = "Coğrafiya",           Grade = 11, TeacherId = teachers[2].Id, TeacherFirstName = teachers[2].ApplicationUser?.FirstName ?? "Könül", TeacherLastName = teachers[2].ApplicationUser?.LastName ?? "Məmmədova" },
                    new Lesson { Code = "İNG",  Name = "İngilis dili",        Grade = 9,  TeacherId = teachers[3].Id, TeacherFirstName = teachers[3].ApplicationUser?.FirstName ?? "Rauf", TeacherLastName = teachers[3].ApplicationUser?.LastName ?? "İsmayılov" },
                    new Lesson { Code = "İNF",  Name = "İnformatika",         Grade = 11, TeacherId = teachers[4].Id, TeacherFirstName = teachers[4].ApplicationUser?.FirstName ?? "Sevinc", TeacherLastName = teachers[4].ApplicationUser?.LastName ?? "Quliyeva" },
                };
                await _context.Lessons.AddRangeAsync(sampleLessons);
                await _context.SaveChangesAsync();
            }

            // Seed Sample Exams
            if (false)
            {
                var students = await _context.Students.ToListAsync();
                var lessons  = await _context.Lessons.ToListAsync();

                // Her şagird üçün müxtəlif dərslərdən imtahan qeydləri
                // var sampleExams = new List<Exam>
                {
                    // Əli Hüseynov — 9-cu sinif
                    // new Exam { StudentId = students[0].Id, LessonId = lessons[0].Id, ExamDate = new DateTime(2025, 11, 10), Score = 4 },
                    // new Exam { StudentId = students[0].Id, LessonId = lessons[1].Id, ExamDate = new DateTime(2025, 11, 17), Score = 4 },
                    // new Exam { StudentId = students[0].Id, LessonId = lessons[5].Id, ExamDate = new DateTime(2025, 12, 5),  Score = 5 },

                    // Leyla Babayeva — 9-cu sinif
                    // new Exam { StudentId = students[1].Id, LessonId = lessons[0].Id, ExamDate = new DateTime(2025, 11, 10), Score = 5 },
                    // new Exam { StudentId = students[1].Id, LessonId = lessons[8].Id, ExamDate = new DateTime(2025, 11, 20), Score = 5 },
                    // new Exam { StudentId = students[1].Id, LessonId = lessons[5].Id, ExamDate = new DateTime(2025, 12, 5),  Score = 4 },

                    // Murad Əsgərov — 10-cu sinif
                    // new Exam { StudentId = students[2].Id, LessonId = lessons[2].Id, ExamDate = new DateTime(2025, 11, 12), Score = 3 },
                    // new Exam { StudentId = students[2].Id, LessonId = lessons[3].Id, ExamDate = new DateTime(2025, 11, 19), Score = 4 },
                    // new Exam { StudentId = students[2].Id, LessonId = lessons[6].Id, ExamDate = new DateTime(2025, 12, 8),  Score = 3 },

                    // Nigar Rzayeva — 10-cu sinif
                    // new Exam { StudentId = students[3].Id, LessonId = lessons[2].Id, ExamDate = new DateTime(2025, 11, 12), Score = 5 },
                    // new Exam { StudentId = students[3].Id, LessonId = lessons[6].Id, ExamDate = new DateTime(2025, 12, 8),  Score = 4 },
                    // new Exam { StudentId = students[3].Id, LessonId = lessons[3].Id, ExamDate = new DateTime(2025, 11, 19), Score = 5 },

                    // Orxan Nəsirov — 11-ci sinif
                    // new Exam { StudentId = students[4].Id, LessonId = lessons[4].Id, ExamDate = new DateTime(2025, 11, 14), Score = 4 },
                    // new Exam { StudentId = students[4].Id, LessonId = lessons[7].Id, ExamDate = new DateTime(2025, 12, 2),  Score = 3 },
                    // new Exam { StudentId = students[4].Id, LessonId = lessons[9].Id, ExamDate = new DateTime(2025, 12, 15), Score = 5 },

                    // Şəbnəm Qəhrəmanova — 11-ci sinif
                    // new Exam { StudentId = students[5].Id, LessonId = lessons[4].Id, ExamDate = new DateTime(2025, 11, 14), Score = 4 },
                    // new Exam { StudentId = students[5].Id, LessonId = lessons[9].Id, ExamDate = new DateTime(2025, 12, 15), Score = 5 },
                    // new Exam { StudentId = students[5].Id, LessonId = lessons[7].Id, ExamDate = new DateTime(2025, 12, 2),  Score = 4 },

                    // Tural Abbasov — 9-cu sinif
                    // new Exam { StudentId = students[6].Id, LessonId = lessons[0].Id, ExamDate = new DateTime(2025, 11, 10), Score = 3 },
                    // new Exam { StudentId = students[6].Id, LessonId = lessons[5].Id, ExamDate = new DateTime(2025, 12, 5),  Score = 4 },
                    // new Exam { StudentId = students[6].Id, LessonId = lessons[8].Id, ExamDate = new DateTime(2025, 11, 20), Score = 4 },

                    // Gülnar Məlikova — 10-cu sinif
                    // new Exam { StudentId = students[7].Id, LessonId = lessons[2].Id, ExamDate = new DateTime(2025, 11, 12), Score = 5 },
                    // new Exam { StudentId = students[7].Id, LessonId = lessons[3].Id, ExamDate = new DateTime(2025, 11, 19), Score = 4 },
                    // new Exam { StudentId = students[7].Id, LessonId = lessons[6].Id, ExamDate = new DateTime(2025, 12, 8),  Score = 5 },

                    // Fərid Cəfərov — 11-ci sinif
                    // new Exam { StudentId = students[8].Id, LessonId = lessons[4].Id, ExamDate = new DateTime(2025, 11, 14), Score = 3 },
                    // new Exam { StudentId = students[8].Id, LessonId = lessons[7].Id, ExamDate = new DateTime(2025, 12, 2),  Score = 4 },
                    // new Exam { StudentId = students[8].Id, LessonId = lessons[9].Id, ExamDate = new DateTime(2025, 12, 15), Score = 4 },

                    // Xədicə Sultanova — 9-cu sinif
                    // new Exam { StudentId = students[9].Id, LessonId = lessons[0].Id, ExamDate = new DateTime(2025, 11, 10), Score = 5 },
                    // new Exam { StudentId = students[9].Id, LessonId = lessons[5].Id, ExamDate = new DateTime(2025, 12, 5),  Score = 5 },
                    // new Exam { StudentId = students[9].Id, LessonId = lessons[8].Id, ExamDate = new DateTime(2025, 11, 20), Score = 5 },
                };

                // await _context.Exams.AddRangeAsync(sampleExams);
                await _context.SaveChangesAsync();
            }

            // Seed StudentLessons based on existing Exams so students are enrolled in the lessons they took exams for
            if (!await _context.Set<StudentLesson>().AnyAsync())
            {
                var existingExams = new List<dynamic>();
                if (existingExams.Any())
                {
                    var studentLessons = existingExams
                        .Select(e => new { e.StudentId, e.LessonId })
                        .Distinct()
                        .Select(x => new StudentLesson { StudentId = x.StudentId, LessonId = x.LessonId })
                        .ToList();
                    await _context.Set<StudentLesson>().AddRangeAsync(studentLessons);
                    await _context.SaveChangesAsync();
                }
            }
        }
    }
}



