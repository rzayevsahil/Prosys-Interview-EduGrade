using System.Collections.Generic;
using EduGrade.Domain.Common;

namespace EduGrade.Domain.Entities
{
    public class Claim : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;

        public virtual ICollection<RoleClaim> RoleClaims { get; set; } = new List<RoleClaim>();
    }
}