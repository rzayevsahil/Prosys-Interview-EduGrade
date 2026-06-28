namespace EduGrade.Application.DTOs.Teacher
{
    public class TeacherDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int? ApplicationUserId { get; set; }
        public string CreatedAt { get; set; } = string.Empty;
    }
}