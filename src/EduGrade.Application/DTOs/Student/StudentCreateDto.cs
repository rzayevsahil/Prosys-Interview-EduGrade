namespace EduGrade.Application.DTOs.Student
{
    public class StudentCreateDto
    {
        public int Number { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public short Grade { get; set; }
    }
}