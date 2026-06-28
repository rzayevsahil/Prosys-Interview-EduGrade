using System;

namespace EduGrade.Application.DTOs.Exam
{
    public class ExamDto
    {
        public int Id { get; set; }
        public int LessonId { get; set; }
        public string LessonCode { get; set; } = string.Empty;
        public string LessonName { get; set; } = string.Empty;
        public int StudentId { get; set; }
        public int StudentNumber { get; set; }
        public string StudentFirstName { get; set; } = string.Empty;
        public string StudentLastName { get; set; } = string.Empty;
        public DateTime ExamDate { get; set; }
        public byte Score { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}