using System.Collections.Generic;
using System.Threading.Tasks;
using EduGrade.Application.DTOs.Common;
using EduGrade.Application.DTOs.Teacher;
using EduGrade.Application.DTOs.Lesson;

namespace EduGrade.Application.Interfaces
{
    public interface ITeacherService
    {
        Task<PagedResponse<TeacherDto>> GetTeachersAsync(TeacherQueryParameters query);
        Task<TeacherDto?> GetByIdAsync(int id);
        Task<TeacherDto> CreateAsync(TeacherCreateDto dto);
        Task<TeacherDto?> UpdateAsync(int id, TeacherCreateDto dto);
        Task<bool> DeleteAsync(int id);
        Task<List<LessonDto>> GetTeacherLessonsAsync(int teacherId);
    }
}