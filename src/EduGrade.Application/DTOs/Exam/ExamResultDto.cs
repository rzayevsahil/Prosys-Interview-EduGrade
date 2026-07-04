namespace EduGrade.Application.DTOs.Exam
{
    public class ExamResultDto
    {
        public int Id { get; set; }
        public int ExamSessionId { get; set; }
        public int StudentId { get; set; }
        public int StudentNumber { get; set; }
        public string StudentFirstName { get; set; } = string.Empty;
        public string StudentLastName { get; set; } = string.Empty;

        // Session Information
        public string LessonCode { get; set; } = string.Empty;
        public string LessonName { get; set; } = string.Empty;
        public System.DateTime ExamDate { get; set; }
        public string? SessionTitle { get; set; }

        public byte? Score { get; set; }
    }
}
