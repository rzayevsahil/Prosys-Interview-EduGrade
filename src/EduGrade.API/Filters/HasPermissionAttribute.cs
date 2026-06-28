using Microsoft.AspNetCore.Authorization;

namespace EduGrade.API.Filters
{
    public class HasPermissionAttribute : AuthorizeAttribute
    {
        public HasPermissionAttribute(string permission) : base(policy: permission)
        {
        }
    }
}
