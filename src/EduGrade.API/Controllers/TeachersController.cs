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
        [HasPermission("Teacher.View")]
        public async Task<IActionResult> GetAll([FromQuery] TeacherQueryParameters query)
        {
            var result = await _teacherService.GetTeachersAsync(query);
            return Ok(result);
        }

        [HttpGet("{id}")]
        [HasPermission("Teacher.View")]
        public async Task<IActionResult> GetById(int id)
        {
            var teacher = await _teacherService.GetByIdAsync(id);
            return teacher == null ? NotFound() : Ok(teacher);
        }

        [HttpPost]
        [HasPermission("Teacher.Create")]
        public async Task<IActionResult> Create([FromBody] TeacherCreateDto dto)
        {
            var created = await _teacherService.CreateAsync(dto);
            await _logService.LogActivityAsync(CurrentUserId, CurrentUsername, "Create Teacher", $"Created teacher: {created.FirstName} {created.LastName}", ClientIpAddress);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        [HasPermission("Teacher.Update")]
        public async Task<IActionResult> Update(int id, [FromBody] TeacherCreateDto dto)
        {
            var updated = await _teacherService.UpdateAsync(id, dto);
            if (updated == null) return NotFound();
            await _logService.LogActivityAsync(CurrentUserId, CurrentUsername, "Update Teacher", $"Updated teacher ID: {id}", ClientIpAddress);
            return Ok(updated);
        }

        [HttpDelete("{id}")]
        [HasPermission("Teacher.Delete")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _teacherService.DeleteAsync(id);
            if (!success) return NotFound();
            await _logService.LogActivityAsync(CurrentUserId, CurrentUsername, "Delete Teacher", $"Soft deleted teacher ID: {id}", ClientIpAddress);
            return NoContent();
        }

        [HttpGet("{id}/lessons")]
        [HasPermission("Lesson.View")]
        public async Task<IActionResult> GetTeacherLessons(int id)
        {
            var lessons = await _teacherService.GetTeacherLessonsAsync(id);
            return Ok(lessons);
        }
    }
}
