using EduGrade.Application.Common.Results;
using System.Collections.Generic;
using System.Threading.Tasks;
using EduGrade.Application.DTOs.Common;
using EduGrade.Application.DTOs.Lesson;
using EduGrade.Application.DTOs.Student;

namespace EduGrade.Application.Interfaces
{
    public interface ILessonService
    {
        Task<IDataResult<PagedResponse<LessonDto>>> GetLessonsAsync(LessonQueryParameters query);
        Task<IDataResult<LessonDto>> GetByIdAsync(int id);
        Task<IDataResult<LessonDto>> CreateAsync(LessonCreateDto dto);
        Task<IDataResult<LessonDto>> UpdateAsync(int id, LessonCreateDto dto);
        Task<IResult> DeleteAsync(int id);
        
        Task<IResult> RegisterStudentAsync(int lessonId, int studentId);
        Task<IResult> UnregisterStudentAsync(int lessonId, int studentId);
        Task<IDataResult<List<StudentDto>>> GetRegisteredStudentsAsync(int lessonId);
        Task<IDataResult<List<LessonDto>>> GetLessonsByTeacherAsync(string firstName, string lastName);
    }
}
