using System;
using EduGrade.Application.DTOs.Common;

namespace EduGrade.Application.DTOs.Exam
{
    public class ExamQueryParameters : QueryParameters
    {
        public int? StudentId { get; set; }
        public int? LessonId { get; set; }
        public DateTime? ExamDate { get; set; }
        public byte? MinScore { get; set; }
        public byte? MaxScore { get; set; }
        public int? StudentNumber { get; set; }
        public string? SearchTerm { get; set; }
        public int? ForStudentAppUserId { get; set; }
        public int? ForTeacherAppUserId { get; set; }
    }
}