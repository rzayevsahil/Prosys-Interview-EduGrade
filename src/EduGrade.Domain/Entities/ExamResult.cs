using EduGrade.Domain.Common;

namespace EduGrade.Domain.Entities
{
    public class ExamResult : BaseEntity
    {
        public int ExamSessionId { get; set; }
        public virtual ExamSession ExamSession { get; set; } = null!;

        public int StudentId { get; set; }
        public virtual Student Student { get; set; } = null!;

        public byte? Score { get; set; }
    }
}
