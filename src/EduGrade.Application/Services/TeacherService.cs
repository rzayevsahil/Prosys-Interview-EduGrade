using EduGrade.Application.Common.Results;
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

        public async Task<IDataResult<PagedResponse<TeacherDto>>> GetTeachersAsync(TeacherQueryParameters query)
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

            return new SuccessDataResult<PagedResponse<TeacherDto>>(await teachersQuery.ToPagedResponseAsync<Teacher, TeacherDto>(query, _mapper));
        }

        public async Task<IDataResult<TeacherDto>> GetByIdAsync(int id)
        {
            var teacher = await _unitOfWork.Repository<Teacher>().Query()
                .Include(x => x.ApplicationUser)
                .FirstOrDefaultAsync(x => x.Id == id);
            return teacher == null ? new ErrorDataResult<TeacherDto>("Teacher not found") : new SuccessDataResult<TeacherDto>(_mapper.Map<TeacherDto>(teacher));
        }

        public async Task<IDataResult<TeacherDto>> CreateAsync(TeacherCreateDto dto)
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
            if (!success.Success) throw new System.Exception("Failed to register teacher user.");

            var teacher = await _unitOfWork.Repository<Teacher>().Query()
                .Include(x => x.ApplicationUser)
                .FirstOrDefaultAsync(x => x.Email == dto.Email);
            
            if (teacher == null) throw new System.Exception("Failed to retrieve created teacher.");
            
            return new SuccessDataResult<TeacherDto>(_mapper.Map<TeacherDto>(teacher), "M�?llim u�urla yenil?ndi.");
        }

        public async Task<IDataResult<TeacherDto>> UpdateAsync(int id, TeacherCreateDto dto)
        {
            var teacher = await _unitOfWork.Repository<Teacher>().Query()
                .Include(x => x.ApplicationUser)
                .FirstOrDefaultAsync(x => x.Id == id);
            if (teacher == null) return new ErrorDataResult<TeacherDto>("Teacher not found");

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
            return new SuccessDataResult<TeacherDto>(_mapper.Map<TeacherDto>(teacher), "M�?llim u�urla yenil?ndi.");
        }

        public async Task<IResult> DeleteAsync(int id)
        {
            var teacher = await _unitOfWork.Repository<Teacher>().GetByIdAsync(id);
            if (teacher == null) return new ErrorResult("Teacher not found");

            _unitOfWork.Repository<Teacher>().Delete(teacher);
            await _unitOfWork.SaveChangesAsync();
            return new SuccessResult("M�?llim u�urla silindi.");
        }

        public async Task<IDataResult<List<LessonDto>>> GetTeacherLessonsAsync(int teacherId)
        {
            var lessons = await _unitOfWork.Repository<Lesson>().Query()
                .Where(x => x.TeacherId == teacherId)
                .ToListAsync();

            return new SuccessDataResult<List<LessonDto>>(_mapper.Map<List<LessonDto>>(lessons));
        }
    }
}




