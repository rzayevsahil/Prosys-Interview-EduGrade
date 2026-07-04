using System;

namespace EduGrade.Application.DTOs.Exam
{
    public class ExamSessionUpdateDto
    {
        public DateTime ExamDate { get; set; }
        public string? Title { get; set; }
    }
}
