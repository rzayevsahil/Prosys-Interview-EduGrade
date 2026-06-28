using EduGrade.Domain.Common;

namespace EduGrade.Domain.Entities
{
    public class RoleClaim : BaseEntity
    {
        public int RoleId { get; set; }
        public virtual Role Role { get; set; } = null!;

        public int ClaimId { get; set; }
        public virtual Claim Claim { get; set; } = null!;
    }
}