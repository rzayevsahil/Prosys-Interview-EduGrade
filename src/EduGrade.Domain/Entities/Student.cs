using System.Collections.Generic;
using EduGrade.Domain.Common;

namespace EduGrade.Domain.Entities
{
    public class Student : BaseEntity
    {
        public int Number { get; set; }
        public short Grade { get; set; }

        public int? ApplicationUserId { get; set; }
        public virtual ApplicationUser? ApplicationUser { get; set; }

        public virtual ICollection<Exam> Exams { get; set; } = new List<Exam>();
        public virtual ICollection<StudentLesson> StudentLessons { get; set; } = new List<StudentLesson>();
    }
}