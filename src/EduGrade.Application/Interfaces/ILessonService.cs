using System.Collections.Generic;
using System.Threading.Tasks;
using EduGrade.Application.DTOs.Common;
using EduGrade.Application.DTOs.Lesson;
using EduGrade.Application.DTOs.Student;

namespace EduGrade.Application.Interfaces
{
    public interface ILessonService
    {
        Task<PagedResponse<LessonDto>> GetLessonsAsync(LessonQueryParameters query);
        Task<LessonDto?> GetByIdAsync(int id);
        Task<LessonDto> CreateAsync(LessonCreateDto dto);
        Task<LessonDto?> UpdateAsync(int id, LessonCreateDto dto);
        Task<bool> DeleteAsync(int id);
        
        Task<bool> RegisterStudentAsync(int lessonId, int studentId);
        Task<bool> UnregisterStudentAsync(int lessonId, int studentId);
        Task<List<StudentDto>> GetRegisteredStudentsAsync(int lessonId);
        Task<List<LessonDto>> GetLessonsByTeacherAsync(string firstName, string lastName);
    }
}