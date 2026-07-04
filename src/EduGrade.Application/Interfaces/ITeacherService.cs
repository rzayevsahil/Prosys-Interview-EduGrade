using EduGrade.Application.Common.Results;
using System.Collections.Generic;
using System.Threading.Tasks;
using EduGrade.Application.DTOs.Common;
using EduGrade.Application.DTOs.Teacher;
using EduGrade.Application.DTOs.Lesson;

namespace EduGrade.Application.Interfaces
{
    public interface ITeacherService
    {
        Task<IDataResult<PagedResponse<TeacherDto>>> GetTeachersAsync(TeacherQueryParameters query);
        Task<IDataResult<TeacherDto>> GetByIdAsync(int id);
        Task<IDataResult<TeacherDto>> CreateAsync(TeacherCreateDto dto);
        Task<IDataResult<TeacherDto>> UpdateAsync(int id, TeacherCreateDto dto);
        Task<IResult> DeleteAsync(int id);
        Task<IDataResult<List<LessonDto>>> GetTeacherLessonsAsync(int teacherId);
    }
}
