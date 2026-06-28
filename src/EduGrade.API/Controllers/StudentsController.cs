using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EduGrade.API.Filters;
using EduGrade.Application.DTOs.Student;
using EduGrade.Application.Interfaces;

namespace EduGrade.API.Controllers
{
    [Authorize]
    public class StudentsController : BaseApiController
    {
        private readonly IStudentService _studentService;
        private readonly ISystemLogService _logService;

        public StudentsController(IStudentService studentService, ISystemLogService logService)
        {
            _studentService = studentService;
            _logService = logService;
        }

        [HttpGet]
        [HasPermission("Student.View")]
        public async Task<IActionResult> GetAll([FromQuery] StudentQueryParameters query)
        {
            var result = await _studentService.GetStudentsAsync(query);
            return Ok(result);
        }

        [HttpGet("me")]
        [Authorize]
        public async Task<IActionResult> GetMe()
        {
            if (CurrentUserId == null) return Unauthorized();
            var student = await _studentService.GetByAppUserIdAsync(CurrentUserId.Value);
            if (student == null) return NotFound();
            return Ok(student);
        }

        [HttpGet("{id}")]
        [HasPermission("Student.View")]
        public async Task<IActionResult> GetById(int id)
        {
            var student = await _studentService.GetByIdAsync(id);
            if (student == null) return NotFound();
            return Ok(student);
        }

        [HttpPost]
        [HasPermission("Student.Create")]
        public async Task<IActionResult> Create([FromBody] StudentCreateDto dto)
        {
            var student = await _studentService.CreateAsync(dto);
            await _logService.LogActivityAsync(CurrentUserId, CurrentUsername, "Create Student", $"Created student: No {student.Number} - {student.FirstName} {student.LastName}", ClientIpAddress);
            return CreatedAtAction(nameof(GetById), new { id = student.Id }, student);
        }

        [HttpPut("{id}")]
        [HasPermission("Student.Update")]
        public async Task<IActionResult> Update(int id, [FromBody] StudentCreateDto dto)
        {
            var student = await _studentService.UpdateAsync(id, dto);
            if (student == null) return NotFound();

            await _logService.LogActivityAsync(CurrentUserId, CurrentUsername, "Update Student", $"Updated student ID: {id} (No {dto.Number})", ClientIpAddress);
            return Ok(student);
        }

        [HttpDelete("{id}")]
        [HasPermission("Student.Delete")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _studentService.DeleteAsync(id);
            if (!success) return NotFound();

            await _logService.LogActivityAsync(CurrentUserId, CurrentUsername, "Delete Student", $"Soft deleted student ID: {id}", ClientIpAddress);
            return NoContent();
        }

        [HttpGet("{id}/exams")]
        [HasPermission("Exam.View")]
        public async Task<IActionResult> GetExams(int id)
        {
            var exams = await _studentService.GetStudentExamsAsync(id);
            return Ok(exams);
        }

        [HttpGet("{id}/lessons")]
        [HasPermission("Lesson.View")]
        public async Task<IActionResult> GetLessons(int id)
        {
            var lessons = await _studentService.GetStudentLessonsAsync(id);
            return Ok(lessons);
        }
    }
}
