using System;

namespace EduGrade.Application.DTOs.Exam
{
    public class ExamSessionCreateDto
    {
        public int LessonId { get; set; }
        public DateTime ExamDate { get; set; }
        public string? Title { get; set; }
    }
}
