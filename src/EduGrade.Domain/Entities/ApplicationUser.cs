using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;

namespace EduGrade.Domain.Entities
{
    public class ApplicationUser : IdentityUser<int>
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;

        public string? RefreshToken { get; set; }
        public System.DateTime? RefreshTokenExpiryTime { get; set; }

        public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
        public virtual Teacher? Teacher { get; set; }
        public virtual Student? Student { get; set; }
    }
}
