using System;
using System.Collections.Generic;

namespace EduGrade.Application.DTOs.Exam
{
    public class ExamSessionDto
    {
        public int Id { get; set; }
        public int LessonId { get; set; }
        public string LessonCode { get; set; } = string.Empty;
        public string LessonName { get; set; } = string.Empty;
        public DateTime ExamDate { get; set; }
        public string? Title { get; set; }
        public string? TeacherName { get; set; }

        // Özet istatistikler
        public int TotalStudents { get; set; }
        public int GradedStudents { get; set; }
        public double? AverageScore { get; set; }
        public byte? StudentScore { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
