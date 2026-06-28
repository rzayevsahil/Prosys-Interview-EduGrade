using System;

namespace EduGrade.Application.DTOs.Exam
{
    public class ExamCreateDto
    {
        public int LessonId { get; set; }
        public int StudentId { get; set; }
        public DateTime ExamDate { get; set; }
        public byte Score { get; set; }
    }
}