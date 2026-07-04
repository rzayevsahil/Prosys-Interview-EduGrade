using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EduGrade.API.Filters;
using EduGrade.Application.DTOs.Teacher;
using EduGrade.Application.Interfaces;

namespace EduGrade.API.Controllers
{
    [Authorize]
    public class TeachersController : BaseApiController
    {
        private readonly ITeacherService _teacherService;
        private readonly ISystemLogService _logService;

        public TeachersController(ITeacherService teacherService, ISystemLogService logService)
        {
            _teacherService = teacherService;
            _logService = logService;
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAll([FromQuery] TeacherQueryParameters query)
        {
            var result = await _teacherService.GetTeachersAsync(query);
            return result.Success ? Ok(result.Data) : BadRequest(result.Message);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetById(int id)
        {
            var teacher = await _teacherService.GetByIdAsync(id);
            return teacher.Success ? Ok(teacher.Data) : NotFound(teacher.Message);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] TeacherCreateDto dto)
        {
            var created = await _teacherService.CreateAsync(dto);
            await _logService.LogActivityAsync(CurrentUserId, CurrentUsername, "Create Teacher", $"Created teacher: {created.Data.FirstName} {created.Data.LastName}", ClientIpAddress);
            return CreatedAtAction(nameof(GetById), new { id = created.Data.Id }, new { Message = "Müəllim uğurla yaradıldı.", Data = created });
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] TeacherCreateDto dto)
        {
            var updated = await _teacherService.UpdateAsync(id, dto);
            if (!updated.Success) return NotFound(updated.Message);
            await _logService.LogActivityAsync(CurrentUserId, CurrentUsername, "Update Teacher", $"Updated teacher ID: {id}", ClientIpAddress);
            return Ok(new { Message = "Müəllim uğurla yeniləndi.", Data = updated });
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _teacherService.DeleteAsync(id);
            if (!success.Success) return NotFound(success.Message);
            await _logService.LogActivityAsync(CurrentUserId, CurrentUsername, "Delete Teacher", $"Soft deleted teacher ID: {id}", ClientIpAddress);
            return Ok(new { Message = "Müəllim uğurla silindi." });
        }

        [HttpGet("{id}/lessons")]
        [HasPermission("Lesson.View")]
        public async Task<IActionResult> GetTeacherLessons(int id)
        {
            var lessons = await _teacherService.GetTeacherLessonsAsync(id);
            return lessons.Success ? Ok(lessons.Data) : BadRequest(lessons.Message);
        }
    }
}


