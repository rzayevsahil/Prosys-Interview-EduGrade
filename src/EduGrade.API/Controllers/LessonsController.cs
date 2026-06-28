using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EduGrade.API.Filters;
using EduGrade.Application.DTOs.Lesson;
using EduGrade.Application.Interfaces;

namespace EduGrade.API.Controllers
{
    [Authorize]
    public class LessonsController : BaseApiController
    {
        private readonly ILessonService _lessonService;
        private readonly ISystemLogService _logService;

        public LessonsController(ILessonService lessonService, ISystemLogService logService)
        {
            _lessonService = lessonService;
            _logService = logService;
        }

        [HttpGet]
        [HasPermission("Lesson.View")]
        public async Task<IActionResult> GetAll([FromQuery] LessonQueryParameters query)
        {
            if (IsStudent)
                query.ForStudentAppUserId = CurrentUserId;
            else if (IsTeacher)
                query.ForTeacherAppUserId = CurrentUserId;

            var result = await _lessonService.GetLessonsAsync(query);
            return Ok(result);
        }

        [HttpGet("{id}")]
        [HasPermission("Lesson.View")]
        public async Task<IActionResult> GetById(int id)
        {
            var lesson = await _lessonService.GetByIdAsync(id);
            if (lesson == null) return NotFound();
            return Ok(lesson);
        }

        [HttpPost]
        [HasPermission("Lesson.Create")]
        public async Task<IActionResult> Create([FromBody] LessonCreateDto dto)
        {
            var lesson = await _lessonService.CreateAsync(dto);
            await _logService.LogActivityAsync(CurrentUserId, CurrentUsername, "Create Lesson", $"Created lesson: {lesson.Code} - {lesson.Name}", ClientIpAddress);
            return CreatedAtAction(nameof(GetById), new { id = lesson.Id }, lesson);
        }

        [HttpPut("{id}")]
        [HasPermission("Lesson.Update")]
        public async Task<IActionResult> Update(int id, [FromBody] LessonCreateDto dto)
        {
            var lesson = await _lessonService.UpdateAsync(id, dto);
            if (lesson == null) return NotFound();
            
            await _logService.LogActivityAsync(CurrentUserId, CurrentUsername, "Update Lesson", $"Updated lesson ID: {id} ({dto.Code})", ClientIpAddress);
            return Ok(lesson);
        }

        [HttpDelete("{id}")]
        [HasPermission("Lesson.Delete")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _lessonService.DeleteAsync(id);
            if (!success) return NotFound();

            await _logService.LogActivityAsync(CurrentUserId, CurrentUsername, "Delete Lesson", $"Soft deleted lesson ID: {id}", ClientIpAddress);
            return NoContent();
        }

        [HttpPost("{id}/students/{studentId}")]
        [HasPermission("Lesson.Update")]
        public async Task<IActionResult> RegisterStudent(int id, int studentId)
        {
            var success = await _lessonService.RegisterStudentAsync(id, studentId);
            if (!success) return BadRequest(new { message = "Failed to register student. Lesson or Student may not exist." });

            await _logService.LogActivityAsync(CurrentUserId, CurrentUsername, "Register Student", $"Registered Student ID: {studentId} to Lesson ID: {id}", ClientIpAddress);
            return Ok(new { message = "Student registered to lesson successfully." });
        }

        [HttpDelete("{id}/students/{studentId}")]
        [HasPermission("Lesson.Update")]
        public async Task<IActionResult> UnregisterStudent(int id, int studentId)
        {
            var success = await _lessonService.UnregisterStudentAsync(id, studentId);
            if (!success) return NotFound(new { message = "Registration record not found." });

            await _logService.LogActivityAsync(CurrentUserId, CurrentUsername, "Unregister Student", $"Unregistered Student ID: {studentId} from Lesson ID: {id}", ClientIpAddress);
            return Ok(new { message = "Student unregistered from lesson successfully." });
        }

        [HttpGet("{id}/students")]
        [HasPermission("Student.View")]
        public async Task<IActionResult> GetRegisteredStudents(int id)
        {
            var students = await _lessonService.GetRegisteredStudentsAsync(id);
            return Ok(students);
        }

        [HttpGet("teacher")]
        [HasPermission("Lesson.View")]
        public async Task<IActionResult> GetByTeacher([FromQuery] string firstName, [FromQuery] string lastName)
        {
            var lessons = await _lessonService.GetLessonsByTeacherAsync(firstName, lastName);
            return Ok(lessons);
        }
    }
}
