using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace EduGrade.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public abstract class BaseApiController : ControllerBase
    {
        protected int? CurrentUserId
        {
            get
            {
                var idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                return int.TryParse(idClaim, out var id) ? id : null;
            }
        }

        protected string CurrentUsername => User.FindFirst(ClaimTypes.Name)?.Value ?? "Anonymous";

        protected string? ClientIpAddress => HttpContext.Connection.RemoteIpAddress?.ToString();

        protected bool IsStudent => User.IsInRole("Student");
        protected bool IsTeacher => User.IsInRole("Teacher");
        protected bool IsAdmin => User.IsInRole("Admin");
    }
}
