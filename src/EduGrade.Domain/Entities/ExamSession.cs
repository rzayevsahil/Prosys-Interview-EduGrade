using System;
using System.Collections.Generic;
using EduGrade.Domain.Common;

namespace EduGrade.Domain.Entities
{
    public class ExamSession : BaseEntity
    {
        public int LessonId { get; set; }
        public virtual Lesson Lesson { get; set; } = null!;

        public DateTime ExamDate { get; set; }

        public string? Title { get; set; }

        public virtual ICollection<ExamResult> Results { get; set; } = new List<ExamResult>();
    }
}
