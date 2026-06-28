using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using EduGrade.Application.DTOs.Common;
using EduGrade.Application.DTOs.Student;
using EduGrade.Application.DTOs.Lesson;
using EduGrade.Application.DTOs.Exam;
using EduGrade.Application.DTOs.Auth;
using EduGrade.Application.Extensions;
using EduGrade.Application.Interfaces;
using EduGrade.Domain.Entities;

namespace EduGrade.Application.Services
{
    public class StudentService : IStudentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IAuthService _authService;

        public StudentService(IUnitOfWork unitOfWork, IMapper mapper, IAuthService authService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _authService = authService;
        }

        public async Task<PagedResponse<StudentDto>> GetStudentsAsync(StudentQueryParameters query)
        {
            IQueryable<Student> studentsQuery = _unitOfWork.Repository<Student>().Query()
                .Include(x => x.ApplicationUser);

            if (query.Grade.HasValue)
            {
                studentsQuery = studentsQuery.Where(x => x.Grade == query.Grade.Value);
            }

            if (query.Number.HasValue)
            {
                studentsQuery = studentsQuery.Where(x => x.Number == query.Number.Value);
            }

            if (!string.IsNullOrWhiteSpace(query.SearchText))
            {
                studentsQuery = studentsQuery.Where(x => 
                    (x.ApplicationUser != null && x.ApplicationUser.FirstName.Contains(query.SearchText)) || 
                    (x.ApplicationUser != null && x.ApplicationUser.LastName.Contains(query.SearchText)));
            }

            return await studentsQuery.ToPagedResponseAsync<Student, StudentDto>(query, _mapper);
        }

        public async Task<StudentDto?> GetByIdAsync(int id)
        {
            var student = await _unitOfWork.Repository<Student>().Query()
                .Include(x => x.ApplicationUser)
                .FirstOrDefaultAsync(x => x.Id == id);
            return student == null ? null : _mapper.Map<StudentDto>(student);
        }

        public async Task<StudentDto?> GetByAppUserIdAsync(int appUserId)
        {
            var student = await _unitOfWork.Repository<Student>().Query()
                .Include(x => x.ApplicationUser)
                .FirstOrDefaultAsync(x => x.ApplicationUserId == appUserId);
            return student == null ? null : _mapper.Map<StudentDto>(student);
        }

        public async Task<StudentDto?> GetByNumberAsync(int number)
        {
            var student = await _unitOfWork.Repository<Student>().Query()
                .Include(x => x.ApplicationUser)
                .FirstOrDefaultAsync(x => x.Number == number);
            return student == null ? null : _mapper.Map<StudentDto>(student);
        }

        public async Task<StudentDto> CreateAsync(StudentCreateDto dto)
        {
            var regRequest = new RegisterRequestDto
            {
                Role = "Student",
                Username = dto.Number.ToString(),
                Email = $"{dto.Number}@edugrade.com",
                Password = "Password123!",
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                StudentNumber = dto.Number
            };
            var success = await _authService.RegisterAsync(regRequest);
            if (!success) throw new System.Exception("Failed to register student user.");

            var student = await _unitOfWork.Repository<Student>().Query()
                .Include(x => x.ApplicationUser)
                .FirstOrDefaultAsync(x => x.Number == dto.Number);
            
            if (student == null) throw new System.Exception("Failed to retrieve created student.");

            if (student.Grade != dto.Grade)
            {
                student.Grade = dto.Grade;
                _unitOfWork.Repository<Student>().Update(student);
                await _unitOfWork.SaveChangesAsync();
            }

            return _mapper.Map<StudentDto>(student);
        }

        public async Task<StudentDto?> UpdateAsync(int id, StudentCreateDto dto)
        {
            var student = await _unitOfWork.Repository<Student>().Query()
                .Include(x => x.ApplicationUser)
                .FirstOrDefaultAsync(x => x.Id == id);
            if (student == null) return null;

            student.Number = dto.Number;
            student.Grade = dto.Grade;
            if (student.ApplicationUser != null)
            {
                student.ApplicationUser.FirstName = dto.FirstName;
                student.ApplicationUser.LastName = dto.LastName;
                student.ApplicationUser.UserName = dto.Number.ToString();
                student.ApplicationUser.Email = $"{dto.Number}@edugrade.com";
            }

            _unitOfWork.Repository<Student>().Update(student);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<StudentDto>(student);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var student = await _unitOfWork.Repository<Student>().GetByIdAsync(id);
            if (student == null) return false;

            _unitOfWork.Repository<Student>().Delete(student);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<List<ExamDto>> GetStudentExamsAsync(int studentId)
        {
            var exams = await _unitOfWork.Repository<Exam>().Query()
                .Include(x => x.Lesson)
                .Include(x => x.Student)
                .ThenInclude(s => s.ApplicationUser)
                .Where(x => x.StudentId == studentId)
                .ToListAsync();

            return _mapper.Map<List<ExamDto>>(exams);
        }

        public async Task<List<LessonDto>> GetStudentLessonsAsync(int studentId)
        {
            var lessons = await _unitOfWork.Repository<StudentLesson>().Query()
                .Where(x => x.StudentId == studentId)
                .Select(x => x.Lesson)
                .ToListAsync();

            return _mapper.Map<List<LessonDto>>(lessons);
        }
    }
}