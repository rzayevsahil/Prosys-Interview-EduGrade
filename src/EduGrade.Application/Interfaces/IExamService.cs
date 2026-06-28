using System.Collections.Generic;
using System.Threading.Tasks;
using EduGrade.Application.DTOs.Common;
using EduGrade.Application.DTOs.Exam;

namespace EduGrade.Application.Interfaces
{
    public interface IExamService
    {
        Task<PagedResponse<ExamDto>> GetExamsAsync(ExamQueryParameters query);
        Task<ExamDto?> GetByIdAsync(int id);
        Task<ExamDto> CreateAsync(ExamCreateDto dto);
        Task<ExamDto?> UpdateAsync(int id, ExamUpdateDto dto);
        Task<bool> DeleteAsync(int id);
        Task<List<ExamDto>> GetExamsByLessonAsync(int lessonId);
    }
}