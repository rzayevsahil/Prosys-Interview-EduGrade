using System;
using EduGrade.Domain.Common;

namespace EduGrade.Domain.Entities
{
    public class Exam : BaseEntity
    {
        public int LessonId { get; set; }
        public virtual Lesson Lesson { get; set; } = null!;

        public int StudentId { get; set; }
        public virtual Student Student { get; set; } = null!;

        public DateTime ExamDate { get; set; }
        public byte Score { get; set; }
    }
}