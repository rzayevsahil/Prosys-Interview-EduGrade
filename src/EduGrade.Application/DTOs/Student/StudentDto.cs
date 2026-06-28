using System;

namespace EduGrade.Application.DTOs.Student
{
    public class StudentDto
    {
        public int Id { get; set; }
        public int Number { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public short Grade { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}