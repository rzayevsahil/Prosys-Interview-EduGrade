using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EduGrade.API.Filters;
using EduGrade.Application.DTOs.Exam;
using EduGrade.Application.Interfaces;

namespace EduGrade.API.Controllers
{
    [Authorize]
    public class ExamsController : BaseApiController
    {
        private readonly IExamService _examService;
        private readonly ISystemLogService _logService;

        public ExamsController(IExamService examService, ISystemLogService logService)
        {
            _examService = examService;
            _logService = logService;
        }

        [HttpGet]
        [HasPermission("Exam.View")]
        public async Task<IActionResult> GetAll([FromQuery] ExamQueryParameters query)
        {
            if (IsStudent)
                query.ForStudentAppUserId = CurrentUserId;
            else if (IsTeacher)
                query.ForTeacherAppUserId = CurrentUserId;

            var result = await _examService.GetExamsAsync(query);
            return Ok(result);
        }

        [HttpGet("{id}")]
        [HasPermission("Exam.View")]
        public async Task<IActionResult> GetById(int id)
        {
            var exam = await _examService.GetByIdAsync(id);
            if (exam == null) return NotFound();
            return Ok(exam);
        }

        [HttpPost]
        [HasPermission("Exam.Create")]
        public async Task<IActionResult> Create([FromBody] ExamCreateDto dto)
        {
            var exam = await _examService.CreateAsync(dto);
            await _logService.LogActivityAsync(CurrentUserId, CurrentUsername, "Create Exam", $"Created exam score: {exam.Score} for Student ID: {exam.StudentId} in Lesson ID: {exam.LessonId}", ClientIpAddress);
            return CreatedAtAction(nameof(GetById), new { id = exam.Id }, exam);
        }

        [HttpPut("{id}")]
        [HasPermission("Exam.Update")]
        public async Task<IActionResult> Update(int id, [FromBody] ExamUpdateDto dto)
        {
            var exam = await _examService.UpdateAsync(id, dto);
            if (exam == null) return NotFound();

            await _logService.LogActivityAsync(CurrentUserId, CurrentUsername, "Update Exam", $"Updated exam ID: {id} score to: {dto.Score}", ClientIpAddress);
            return Ok(exam);
        }

        [HttpDelete("{id}")]
        [HasPermission("Exam.Delete")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _examService.DeleteAsync(id);
            if (!success) return NotFound();

            await _logService.LogActivityAsync(CurrentUserId, CurrentUsername, "Delete Exam", $"Soft deleted exam ID: {id}", ClientIpAddress);
            return NoContent();
        }
    }
}
