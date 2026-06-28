using EduGrade.Application.DTOs.Common;

namespace EduGrade.Application.DTOs.Lesson
{
    public class LessonQueryParameters : QueryParameters
    {
        public string? SearchText { get; set; }
        public string? Name { get; set; }
        public short? Grade { get; set; }
        public string? TeacherFirstName { get; set; }
        public string? TeacherLastName { get; set; }
        public int? ForStudentAppUserId { get; set; }
        public int? ForTeacherAppUserId { get; set; }
    }
}