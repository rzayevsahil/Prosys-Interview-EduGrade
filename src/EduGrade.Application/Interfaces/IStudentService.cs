using EduGrade.Application.Common.Results;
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
        Task<IDataResult<PagedResponse<StudentDto>>> GetStudentsAsync(StudentQueryParameters query);
        Task<IDataResult<StudentDto>> GetByIdAsync(int id);
        Task<IDataResult<StudentDto>> GetByAppUserIdAsync(int appUserId);
        Task<IDataResult<StudentDto>> GetByNumberAsync(int number);
        Task<IDataResult<StudentDto>> CreateAsync(StudentCreateDto dto);
        Task<IDataResult<StudentDto>> UpdateAsync(int id, StudentCreateDto dto);
        Task<IResult> DeleteAsync(int id);
        Task<IDataResult<List<ExamResultDto>>> GetStudentExamsAsync(int studentId);
        Task<IDataResult<List<LessonDto>>> GetStudentLessonsAsync(int studentId);
    }
}

