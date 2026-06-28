using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using EduGrade.Application.DTOs.Common;
using EduGrade.Application.DTOs.Teacher;
using EduGrade.Application.DTOs.Lesson;
using EduGrade.Application.DTOs.Auth;
using EduGrade.Application.Extensions;
using EduGrade.Application.Interfaces;
using EduGrade.Domain.Entities;

namespace EduGrade.Application.Services
{
    public class TeacherService : ITeacherService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IAuthService _authService;

        public TeacherService(IUnitOfWork unitOfWork, IMapper mapper, IAuthService authService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _authService = authService;
        }

        public async Task<PagedResponse<TeacherDto>> GetTeachersAsync(TeacherQueryParameters query)
        {
            IQueryable<Teacher> teachersQuery = _unitOfWork.Repository<Teacher>().Query()
                .Include(x => x.ApplicationUser);

            if (!string.IsNullOrWhiteSpace(query.SearchText))
            {
                teachersQuery = teachersQuery.Where(x =>
                    (x.ApplicationUser != null && x.ApplicationUser.FirstName.Contains(query.SearchText)) ||
                    (x.ApplicationUser != null && x.ApplicationUser.LastName.Contains(query.SearchText)) ||
                    x.Email.Contains(query.SearchText));
            }

            return await teachersQuery.ToPagedResponseAsync<Teacher, TeacherDto>(query, _mapper);
        }

        public async Task<TeacherDto?> GetByIdAsync(int id)
        {
            var teacher = await _unitOfWork.Repository<Teacher>().Query()
                .Include(x => x.ApplicationUser)
                .FirstOrDefaultAsync(x => x.Id == id);
            return teacher == null ? null : _mapper.Map<TeacherDto>(teacher);
        }

        public async Task<TeacherDto> CreateAsync(TeacherCreateDto dto)
        {
            var regRequest = new RegisterRequestDto
            {
                Role = "Teacher",
                Username = dto.Email,
                Email = dto.Email,
                Password = "Password123!",
                FirstName = dto.FirstName,
                LastName = dto.LastName
            };
            var success = await _authService.RegisterAsync(regRequest);
            if (!success) throw new System.Exception("Failed to register teacher user.");

            var teacher = await _unitOfWork.Repository<Teacher>().Query()
                .Include(x => x.ApplicationUser)
                .FirstOrDefaultAsync(x => x.Email == dto.Email);
            
            if (teacher == null) throw new System.Exception("Failed to retrieve created teacher.");
            
            return _mapper.Map<TeacherDto>(teacher);
        }

        public async Task<TeacherDto?> UpdateAsync(int id, TeacherCreateDto dto)
        {
            var teacher = await _unitOfWork.Repository<Teacher>().Query()
                .Include(x => x.ApplicationUser)
                .FirstOrDefaultAsync(x => x.Id == id);
            if (teacher == null) return null;

            teacher.Email = dto.Email;
            if (teacher.ApplicationUser != null)
            {
                teacher.ApplicationUser.FirstName = dto.FirstName;
                teacher.ApplicationUser.LastName = dto.LastName;
                teacher.ApplicationUser.Email = dto.Email;
                teacher.ApplicationUser.UserName = dto.Email;
            }

            _unitOfWork.Repository<Teacher>().Update(teacher);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<TeacherDto>(teacher);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var teacher = await _unitOfWork.Repository<Teacher>().GetByIdAsync(id);
            if (teacher == null) return false;

            _unitOfWork.Repository<Teacher>().Delete(teacher);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<List<LessonDto>> GetTeacherLessonsAsync(int teacherId)
        {
            var lessons = await _unitOfWork.Repository<Lesson>().Query()
                .Where(x => x.TeacherId == teacherId)
                .ToListAsync();

            return _mapper.Map<List<LessonDto>>(lessons);
        }
    }
}
