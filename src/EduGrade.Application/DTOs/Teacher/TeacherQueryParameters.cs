using EduGrade.Application.DTOs.Common;

namespace EduGrade.Application.DTOs.Teacher
{
    public class TeacherQueryParameters : QueryParameters
    {
        public string? SearchText { get; set; }
    }
}