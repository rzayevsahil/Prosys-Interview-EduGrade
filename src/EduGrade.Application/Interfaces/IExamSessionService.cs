using System.Collections.Generic;
using System.Threading.Tasks;
using EduGrade.Application.DTOs.Common;
using EduGrade.Application.DTOs.Exam;
using EduGrade.Application.Common.Results;

namespace EduGrade.Application.Interfaces
{
    public interface IExamSessionService
    {
        // --- Sınav Oturumları (ExamSession) ---
        Task<IDataResult<PagedResponse<ExamSessionDto>>> GetSessionsAsync(ExamSessionQueryParameters query);
        Task<IDataResult<ExamSessionDto>> GetSessionByIdAsync(int id);
        Task<IDataResult<ExamSessionDto>> CreateSessionAsync(ExamSessionCreateDto dto);
        Task<IDataResult<ExamSessionDto>> UpdateSessionAsync(int id, ExamSessionUpdateDto dto);
        Task<IResult> DeleteSessionAsync(int id);

        // --- Öğrenci Notları (ExamResult) ---
        Task<IDataResult<List<ExamResultDto>>> GetResultsBySessionAsync(int sessionId, int? filterStudentAppUserId = null);
        Task<IDataResult<ExamResultDto>> UpdateResultScoreAsync(int resultId, ExamResultUpdateDto dto);
    }
}
