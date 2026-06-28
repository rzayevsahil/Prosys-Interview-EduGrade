using System.Collections.Generic;
using EduGrade.Domain.Common;

namespace EduGrade.Domain.Entities
{
    public class Teacher : BaseEntity
    {
        public string Email { get; set; } = string.Empty;

        public int? ApplicationUserId { get; set; }
        public virtual ApplicationUser? ApplicationUser { get; set; }

        public virtual ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
    }
}