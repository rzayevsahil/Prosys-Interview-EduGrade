using EduGrade.Application.Common.Results;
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
    public class ExamSessionService : IExamSessionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ExamSessionService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        // ───────────────────────────────────────────────────────────────────────
        // EXAM SESSION CRUD
        // ───────────────────────────────────────────────────────────────────────

        public async Task<IDataResult<PagedResponse<ExamSessionDto>>> GetSessionsAsync(ExamSessionQueryParameters query)
        {
            var sessionsQuery = _unitOfWork.Repository<ExamSession>().Query()
                .Include(x => x.Lesson).ThenInclude(l => l.Teacher).ThenInclude(t => t.ApplicationUser)
                .Include(x => x.Results.Where(r => !r.IsDeleted))
                .AsQueryable();

            if (query.LessonId.HasValue)
                sessionsQuery = sessionsQuery.Where(x => x.LessonId == query.LessonId.Value);

            if (query.ExamDate.HasValue)
                sessionsQuery = sessionsQuery.Where(x => x.ExamDate == query.ExamDate.Value.Date);

            if (query.ForTeacherAppUserId.HasValue)
                sessionsQuery = sessionsQuery.Where(x =>
                    x.Lesson.Teacher != null &&
                    x.Lesson.Teacher.ApplicationUserId == query.ForTeacherAppUserId.Value);

            if (query.ForStudentAppUserId.HasValue)
            {
                sessionsQuery = sessionsQuery.Where(x => 
                    x.Results.Any(r => r.Student.ApplicationUserId == query.ForStudentAppUserId.Value && !r.IsDeleted));
            }

            if (!string.IsNullOrWhiteSpace(query.SearchTerm))
            {
                var term = query.SearchTerm.ToLower();
                sessionsQuery = sessionsQuery.Where(x =>
                    x.Lesson.Name.ToLower().Contains(term) ||
                    x.Lesson.Code.ToLower().Contains(term) ||
                    (x.Title != null && x.Title.ToLower().Contains(term)));
            }

            var pagedResponse = await sessionsQuery.ToPagedResponseAsync<ExamSession, ExamSessionDto>(query, _mapper);

            if (query.ForStudentAppUserId.HasValue && pagedResponse.Items != null && pagedResponse.Items.Any())
            {
                var sessionIds = pagedResponse.Items.Select(x => x.Id).ToList();
                var scores = await _unitOfWork.Repository<ExamResult>().Query()
                    .Where(r => sessionIds.Contains(r.ExamSessionId) && r.Student.ApplicationUserId == query.ForStudentAppUserId.Value && !r.IsDeleted)
                    .Select(r => new { r.ExamSessionId, r.Score })
                    .ToListAsync();
                    
                foreach (var item in pagedResponse.Items)
                {
                    var result = scores.FirstOrDefault(s => s.ExamSessionId == item.Id);
                    item.StudentScore = result?.Score;
                }
            }

            return new SuccessDataResult<PagedResponse<ExamSessionDto>>(pagedResponse);
        }

        public async Task<IDataResult<ExamSessionDto>> GetSessionByIdAsync(int id)
        {
            var session = await _unitOfWork.Repository<ExamSession>().Query()
                .Include(x => x.Lesson).ThenInclude(l => l.Teacher).ThenInclude(t => t.ApplicationUser)
                .Include(x => x.Results.Where(r => !r.IsDeleted))
                .FirstOrDefaultAsync(x => x.Id == id);

            return session == null ? new ErrorDataResult<ExamSessionDto>("Session not found") : new SuccessDataResult<ExamSessionDto>(_mapper.Map<ExamSessionDto>(session));
        }

        public async Task<IDataResult<ExamSessionDto>> CreateSessionAsync(ExamSessionCreateDto dto)
        {
            var examDate = dto.ExamDate.Date;

            // Aynı ders için aynı tarihte zaten sınav var mı?
            var duplicate = await _unitOfWork.Repository<ExamSession>().Query()
                .AnyAsync(x => x.LessonId == dto.LessonId && x.ExamDate == examDate);

            if (duplicate)
                throw new InvalidOperationException("Bu dərs üçün həmin tarixdə artıq bir imtahan mövcuddur.");

            var session = _mapper.Map<ExamSession>(dto);
            session.ExamDate = examDate;

            await _unitOfWork.Repository<ExamSession>().AddAsync(session);
            await _unitOfWork.SaveChangesAsync();

            // O derse kayıtlı tüm öğrenciler için otomatik ExamResult oluştur (Score = null)
            var enrolledStudents = await _unitOfWork.Repository<StudentLesson>().Query()
                .Where(sl => sl.LessonId == dto.LessonId)
                .Select(sl => sl.StudentId)
                .ToListAsync();

            foreach (var studentId in enrolledStudents)
            {
                var result = new ExamResult
                {
                    ExamSessionId = session.Id,
                    StudentId = studentId,
                    Score = null
                };
                await _unitOfWork.Repository<ExamResult>().AddAsync(result);
            }

            await _unitOfWork.SaveChangesAsync();

            return new SuccessDataResult<ExamSessionDto>(await ReloadSessionDto(session.Id), "İmtahan sessiyası uğurla yaradıldı.");
        }

        public async Task<IDataResult<ExamSessionDto>> UpdateSessionAsync(int id, ExamSessionUpdateDto dto)
        {
            var session = await _unitOfWork.Repository<ExamSession>().GetByIdAsync(id);
            if (session == null) return new ErrorDataResult<ExamSessionDto>("Session not found");

            _mapper.Map(dto, session);
            _unitOfWork.Repository<ExamSession>().Update(session);
            await _unitOfWork.SaveChangesAsync();

            return new SuccessDataResult<ExamSessionDto>(await ReloadSessionDto(id), "İmtahan sessiyası uğurla yeniləndi.");
        }

        public async Task<IResult> DeleteSessionAsync(int id)
        {
            var session = await _unitOfWork.Repository<ExamSession>().GetByIdAsync(id);
            if (session == null) return new ErrorResult("Session not found");

            _unitOfWork.Repository<ExamSession>().Delete(session);
            await _unitOfWork.SaveChangesAsync();
            return new SuccessResult("Session deleted successfully");
        }

        // ───────────────────────────────────────────────────────────────────────
        // EXAM RESULTS (per-student scores)
        // ───────────────────────────────────────────────────────────────────────

        public async Task<IDataResult<List<ExamResultDto>>> GetResultsBySessionAsync(int sessionId, int? filterStudentAppUserId = null)
        {
            var query = _unitOfWork.Repository<ExamResult>().Query()
                .Include(r => r.Student)
                    .ThenInclude(s => s.ApplicationUser)
                .Where(r => r.ExamSessionId == sessionId);
                
            if (filterStudentAppUserId.HasValue)
            {
                query = query.Where(r => r.Student.ApplicationUserId == filterStudentAppUserId.Value);
            }
            
            var results = await query.OrderBy(r => r.Student.Number).ToListAsync();

            return new SuccessDataResult<List<ExamResultDto>>(_mapper.Map<List<ExamResultDto>>(results));
        }

        public async Task<IDataResult<ExamResultDto>> UpdateResultScoreAsync(int resultId, ExamResultUpdateDto dto)
        {
            var result = await _unitOfWork.Repository<ExamResult>().GetByIdAsync(resultId);
            if (result == null) return new ErrorDataResult<ExamResultDto>("Result not found");

            result.Score = dto.Score;
            _unitOfWork.Repository<ExamResult>().Update(result);
            await _unitOfWork.SaveChangesAsync();

            var reloaded = await _unitOfWork.Repository<ExamResult>().Query()
                .Include(r => r.Student)
                    .ThenInclude(s => s.ApplicationUser)
                .FirstAsync(r => r.Id == resultId);

            return new SuccessDataResult<ExamResultDto>(_mapper.Map<ExamResultDto>(reloaded), "Score updated successfully");
        }

        // ───────────────────────────────────────────────────────────────────────
        // HELPERS
        // ───────────────────────────────────────────────────────────────────────

        private async Task<ExamSessionDto> ReloadSessionDto(int sessionId)
        {
            var session = await _unitOfWork.Repository<ExamSession>().Query()
                .Include(x => x.Lesson).ThenInclude(l => l.Teacher).ThenInclude(t => t.ApplicationUser)
                .Include(x => x.Results.Where(r => !r.IsDeleted))
                .FirstAsync(x => x.Id == sessionId);

            return _mapper.Map<ExamSessionDto>(session);
        }
    }
}

