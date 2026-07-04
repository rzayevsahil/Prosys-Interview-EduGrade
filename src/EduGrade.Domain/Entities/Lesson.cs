using System.Collections.Generic;
using EduGrade.Domain.Common;

namespace EduGrade.Domain.Entities
{
    public class Lesson : BaseEntity
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public short Grade { get; set; }

        // Denormalize — hızlı okuma için (Teacher entity silinse bile ders kaydı kaybolmaz)
        public string TeacherFirstName { get; set; } = string.Empty;
        public string TeacherLastName { get; set; } = string.Empty;

        // Teacher entity FK (nullable — ders bir Teacher kullanıcısına atanmamış olabilir)
        public int? TeacherId { get; set; }
        public virtual Teacher? Teacher { get; set; }

        public virtual ICollection<ExamSession> ExamSessions { get; set; } = new List<ExamSession>();
        public virtual ICollection<StudentLesson> StudentLessons { get; set; } = new List<StudentLesson>();
    }
}