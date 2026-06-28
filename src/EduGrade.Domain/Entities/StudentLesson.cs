using EduGrade.Domain.Common;

namespace EduGrade.Domain.Entities
{
    public class StudentLesson : BaseEntity
    {
        public int StudentId { get; set; }
        public virtual Student Student { get; set; } = null!;

        public int LessonId { get; set; }
        public virtual Lesson Lesson { get; set; } = null!;
    }
}