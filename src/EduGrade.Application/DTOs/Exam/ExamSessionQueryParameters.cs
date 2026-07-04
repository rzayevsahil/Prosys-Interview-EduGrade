using System;
using EduGrade.Application.DTOs.Common;

namespace EduGrade.Application.DTOs.Exam
{
    public class ExamSessionQueryParameters : QueryParameters
    {
        public int? LessonId { get; set; }
        public DateTime? ExamDate { get; set; }
        public string? SearchTerm { get; set; }

        public int? ForTeacherAppUserId { get; set; }
        public int? ForStudentAppUserId { get; set; }
    }
}
