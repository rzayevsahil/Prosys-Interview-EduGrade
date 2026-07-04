using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EduGrade.API.Filters;
using EduGrade.Application.DTOs.Common;
using EduGrade.Application.Interfaces;

namespace EduGrade.API.Controllers
{
    [Authorize]
    public class LogsController : BaseApiController
    {
        private readonly ISystemLogService _logService;

        public LogsController(ISystemLogService logService)
        {
            _logService = logService;
        }

        [HttpGet]
        [HasPermission("Logs.View")]
        public async Task<IActionResult> GetAll([FromQuery] QueryParameters query)
        {
            var result = await _logService.GetLogsAsync(query);
            return Ok(result);
        }
    }
}

