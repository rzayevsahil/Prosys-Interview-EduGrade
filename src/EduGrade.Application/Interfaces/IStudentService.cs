using System.Collections.Generic;
using System.Threading.Tasks;
using EduGrade.Application.DTOs.Common;
using EduGrade.Application.DTOs.Student;
using EduGrade.Application.DTOs.Lesson;
using EduGrade.Application.DTOs.Exam;

namespace EduGrade.Application.Interfaces
{
    public interface IStudentService
    {
        Task<PagedResponse<StudentDto>> GetStudentsAsync(StudentQueryParameters query);
        Task<StudentDto?> GetByIdAsync(int id);
        Task<StudentDto?> GetByAppUserIdAsync(int appUserId);
        Task<StudentDto?> GetByNumberAsync(int number);
        Task<StudentDto> CreateAsync(StudentCreateDto dto);
        Task<StudentDto?> UpdateAsync(int id, StudentCreateDto dto);
        Task<bool> DeleteAsync(int id);
        Task<List<ExamDto>> GetStudentExamsAsync(int studentId);
        Task<List<LessonDto>> GetStudentLessonsAsync(int studentId);
    }
}