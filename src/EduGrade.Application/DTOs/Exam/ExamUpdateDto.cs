using System;

namespace EduGrade.Application.DTOs.Exam
{
    public class ExamUpdateDto
    {
        public DateTime ExamDate { get; set; }
        public byte Score { get; set; }
    }
}