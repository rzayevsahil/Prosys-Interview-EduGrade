using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using EduGrade.Application.DTOs.Common;
using EduGrade.Application.DTOs.Exam;
using EduGrade.Application.Extensions;
using EduGrade.Application.Interfaces;
using EduGrade.Domain.Entities;

namespace EduGrade.Application.Services
{
    public class ExamService : IExamService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ExamService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<PagedResponse<ExamDto>> GetExamsAsync(ExamQueryParameters query)
        {
            var examsQuery = _unitOfWork.Repository<Exam>().Query()
                .Include(x => x.Lesson)
                .Include(x => x.Student)
                    .ThenInclude(s => s.ApplicationUser)
                .AsQueryable();

            if (query.StudentId.HasValue)
            {
                examsQuery = examsQuery.Where(x => x.StudentId == query.StudentId.Value);
            }

            if (query.LessonId.HasValue)
            {
                examsQuery = examsQuery.Where(x => x.LessonId == query.LessonId.Value);
            }

            if (query.StudentNumber.HasValue)
            {
                examsQuery = examsQuery.Where(x => x.Student.Number == query.StudentNumber.Value);
            }

            if (query.ForStudentAppUserId.HasValue)
            {
                examsQuery = examsQuery.Where(x => x.Student.ApplicationUserId == query.ForStudentAppUserId.Value);
            }
            if (query.ForTeacherAppUserId.HasValue)
            {
                examsQuery = examsQuery.Where(x => x.Lesson.Teacher != null && x.Lesson.Teacher.ApplicationUserId == query.ForTeacherAppUserId.Value);
            }

            if (!string.IsNullOrWhiteSpace(query.SearchTerm))
            {
                var searchTerm = query.SearchTerm.ToLower();
                examsQuery = examsQuery.Where(x => 
                    (x.Student.ApplicationUser != null && (x.Student.ApplicationUser.FirstName.ToLower().Contains(searchTerm) || x.Student.ApplicationUser.LastName.ToLower().Contains(searchTerm))) ||
                    x.Student.Number.ToString().Contains(searchTerm) ||
                    x.Lesson.Name.ToLower().Contains(searchTerm) ||
                    x.Lesson.Code.ToLower().Contains(searchTerm));
            }

            if (query.ExamDate.HasValue)
            {
                examsQuery = examsQuery.Where(x => x.ExamDate == query.ExamDate.Value.Date);
            }

            if (query.MinScore.HasValue)
            {
                examsQuery = examsQuery.Where(x => x.Score >= query.MinScore.Value);
            }

            if (query.MaxScore.HasValue)
            {
                examsQuery = examsQuery.Where(x => x.Score <= query.MaxScore.Value);
            }

            return await examsQuery.ToPagedResponseAsync<Exam, ExamDto>(query, _mapper);
        }

        public async Task<ExamDto?> GetByIdAsync(int id)
        {
            var exam = await _unitOfWork.Repository<Exam>().Query()
                .Include(x => x.Lesson)
                .Include(x => x.Student)
                .FirstOrDefaultAsync(x => x.Id == id);

            return exam == null ? null : _mapper.Map<ExamDto>(exam);
        }

        public async Task<ExamDto> CreateAsync(ExamCreateDto dto)
        {
            var examDate = dto.ExamDate.Date;
            var duplicate = await _unitOfWork.Repository<Exam>().Query()
                .AnyAsync(x =>
                    x.StudentId == dto.StudentId &&
                    x.LessonId == dto.LessonId &&
                    x.ExamDate == examDate);

            if (duplicate)
                throw new InvalidOperationException("Bu tələbənin həmin dərs üçün həmin tarixdə artıq qeydi mövcuddur.");

            var exam = _mapper.Map<Exam>(dto);
            await _unitOfWork.Repository<Exam>().AddAsync(exam);
            await _unitOfWork.SaveChangesAsync();

            var reloadedExam = await _unitOfWork.Repository<Exam>().Query()
                .Include(x => x.Lesson)
                .Include(x => x.Student)
                .FirstAsync(x => x.Id == exam.Id);

            return _mapper.Map<ExamDto>(reloadedExam);
        }

        public async Task<ExamDto?> UpdateAsync(int id, ExamUpdateDto dto)
        {
            var exam = await _unitOfWork.Repository<Exam>().GetByIdAsync(id);
            if (exam == null) return null;

            _mapper.Map(dto, exam);
            _unitOfWork.Repository<Exam>().Update(exam);
            await _unitOfWork.SaveChangesAsync();

            var reloadedExam = await _unitOfWork.Repository<Exam>().Query()
                .Include(x => x.Lesson)
                .Include(x => x.Student)
                .FirstAsync(x => x.Id == exam.Id);

            return _mapper.Map<ExamDto>(reloadedExam);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var exam = await _unitOfWork.Repository<Exam>().GetByIdAsync(id);
            if (exam == null) return false;

            _unitOfWork.Repository<Exam>().Delete(exam);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<List<ExamDto>> GetExamsByLessonAsync(int lessonId)
        {
            var exams = await _unitOfWork.Repository<Exam>().Query()
                .Include(x => x.Lesson)
                .Include(x => x.Student)
                .Where(x => x.LessonId == lessonId)
                .ToListAsync();

            return _mapper.Map<List<ExamDto>>(exams);
        }
    }
}