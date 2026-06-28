using EduGrade.Domain.Common;

namespace EduGrade.Domain.Entities
{
    public class UserRole : BaseEntity
    {
        public int UserId { get; set; }
        public virtual ApplicationUser User { get; set; } = null!;

        public int RoleId { get; set; }
        public virtual Role Role { get; set; } = null!;
    }
}