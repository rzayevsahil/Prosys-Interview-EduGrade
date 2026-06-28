using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using EduGrade.Application.DTOs.Common;
using EduGrade.Application.DTOs.Lesson;
using EduGrade.Application.DTOs.Student;
using EduGrade.Application.Extensions;
using EduGrade.Application.Interfaces;
using EduGrade.Domain.Entities;

namespace EduGrade.Application.Services
{
    public class LessonService : ILessonService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public LessonService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<PagedResponse<LessonDto>> GetLessonsAsync(LessonQueryParameters query)
        {
            var lessonsQuery = _unitOfWork.Repository<Lesson>().Query();

            if (!string.IsNullOrWhiteSpace(query.SearchText))
            {
                lessonsQuery = lessonsQuery.Where(x => 
                    x.Name.Contains(query.SearchText) || 
                    x.Code.Contains(query.SearchText) ||
                    x.TeacherFirstName.Contains(query.SearchText) ||
                    x.TeacherLastName.Contains(query.SearchText));
            }

            if (!string.IsNullOrWhiteSpace(query.Name))
            {
                lessonsQuery = lessonsQuery.Where(x => x.Name.Contains(query.Name));
            }

            if (query.Grade.HasValue)
            {
                lessonsQuery = lessonsQuery.Where(x => x.Grade == query.Grade.Value);
            }

            if (!string.IsNullOrWhiteSpace(query.TeacherFirstName))
            {
                lessonsQuery = lessonsQuery.Where(x => x.TeacherFirstName.Contains(query.TeacherFirstName));
            }

            if (!string.IsNullOrWhiteSpace(query.TeacherLastName))
            {
                lessonsQuery = lessonsQuery.Where(x => x.TeacherLastName.Contains(query.TeacherLastName));
            }

            if (query.ForStudentAppUserId.HasValue)
            {
                lessonsQuery = lessonsQuery.Where(x => x.StudentLessons.Any(sl =>
                    sl.Student.ApplicationUserId == query.ForStudentAppUserId.Value));
            }

            if (query.ForTeacherAppUserId.HasValue)
            {
                lessonsQuery = lessonsQuery.Where(x =>
                    x.Teacher != null && x.Teacher.ApplicationUserId == query.ForTeacherAppUserId.Value);
            }

            return await lessonsQuery.ToPagedResponseAsync<Lesson, LessonDto>(query, _mapper);
        }

        public async Task<LessonDto?> GetByIdAsync(int id)
        {
            var lesson = await _unitOfWork.Repository<Lesson>().GetByIdAsync(id);
            return lesson == null ? null : _mapper.Map<LessonDto>(lesson);
        }

        public async Task<LessonDto> CreateAsync(LessonCreateDto dto)
        {
            var lesson = _mapper.Map<Lesson>(dto);
            await _unitOfWork.Repository<Lesson>().AddAsync(lesson);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<LessonDto>(lesson);
        }

        public async Task<LessonDto?> UpdateAsync(int id, LessonCreateDto dto)
        {
            var lesson = await _unitOfWork.Repository<Lesson>().GetByIdAsync(id);
            if (lesson == null) return null;

            _mapper.Map(dto, lesson);
            _unitOfWork.Repository<Lesson>().Update(lesson);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<LessonDto>(lesson);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var lesson = await _unitOfWork.Repository<Lesson>().GetByIdAsync(id);
            if (lesson == null) return false;

            _unitOfWork.Repository<Lesson>().Delete(lesson);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RegisterStudentAsync(int lessonId, int studentId)
        {
            var lessonExists = await _unitOfWork.Repository<Lesson>().Query().AnyAsync(x => x.Id == lessonId);
            var studentExists = await _unitOfWork.Repository<Student>().Query().AnyAsync(x => x.Id == studentId);
            if (!lessonExists || !studentExists) return false;

            var isAlreadyRegistered = await _unitOfWork.Repository<StudentLesson>().Query()
                .AnyAsync(x => x.LessonId == lessonId && x.StudentId == studentId);
            
            if (isAlreadyRegistered) return true;

            var registration = new StudentLesson
            {
                LessonId = lessonId,
                StudentId = studentId
            };

            await _unitOfWork.Repository<StudentLesson>().AddAsync(registration);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UnregisterStudentAsync(int lessonId, int studentId)
        {
            var registration = await _unitOfWork.Repository<StudentLesson>().Query()
                .FirstOrDefaultAsync(x => x.LessonId == lessonId && x.StudentId == studentId);

            if (registration == null) return false;

            _unitOfWork.Repository<StudentLesson>().Delete(registration);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<List<StudentDto>> GetRegisteredStudentsAsync(int lessonId)
        {
            var students = await _unitOfWork.Repository<StudentLesson>().Query()
                .Where(x => x.LessonId == lessonId)
                .Include(x => x.Student)
                    .ThenInclude(s => s.ApplicationUser)
                .Select(x => x.Student)
                .ToListAsync();

            return _mapper.Map<List<StudentDto>>(students);
        }

        public async Task<List<LessonDto>> GetLessonsByTeacherAsync(string firstName, string lastName)
        {
            var lessons = await _unitOfWork.Repository<Lesson>().Query()
                .Where(x => x.TeacherFirstName.Equals(firstName, StringComparison.OrdinalIgnoreCase) && 
                            x.TeacherLastName.Equals(lastName, StringComparison.OrdinalIgnoreCase))
                .ToListAsync();

            return _mapper.Map<List<LessonDto>>(lessons);
        }
    }
}