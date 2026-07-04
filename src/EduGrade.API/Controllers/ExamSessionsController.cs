using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EduGrade.API.Filters;
using EduGrade.Application.DTOs.Exam;
using EduGrade.Application.Interfaces;

namespace EduGrade.API.Controllers
{
    [Authorize]
    public class ExamSessionsController : BaseApiController
    {
        private readonly IExamSessionService _examSessionService;
        private readonly ISystemLogService _logService;

        public ExamSessionsController(IExamSessionService examSessionService, ISystemLogService logService)
        {
            _examSessionService = examSessionService;
            _logService = logService;
        }

        // ─── EXAM SESSIONS ───────────────────────────────────────────────────

        [HttpGet]
        [HasPermission("Exam.View")]
        public async Task<IActionResult> GetAll([FromQuery] ExamSessionQueryParameters query)
        {
            // Öğretmenler yalnızca kendi derslerinin sınavlarını görebilir
            if (IsTeacher)
                query.ForTeacherAppUserId = CurrentUserId;

            // Öğrenciler yalnızca kendi sınavlarını görebilir
            if (IsStudent)
                query.ForStudentAppUserId = CurrentUserId;

            var result = await _examSessionService.GetSessionsAsync(query);
            return result.Success ? Ok(result.Data) : BadRequest(result.Message);
        }

        [HttpGet("{id}")]
        [HasPermission("Exam.View")]
        public async Task<IActionResult> GetById(int id)
        {
            var session = await _examSessionService.GetSessionByIdAsync(id);
            if (!session.Success) return NotFound(session.Message);
            return Ok(session.Data);
        }

        [HttpPost]
        [HasPermission("Exam.Create")]
        public async Task<IActionResult> Create([FromBody] ExamSessionCreateDto dto)
        {
            var session = await _examSessionService.CreateSessionAsync(dto);
            await _logService.LogActivityAsync(CurrentUserId, CurrentUsername, "Create Exam Session",
                $"Created exam session for Lesson ID: {session.Data.LessonId} on {session.Data.ExamDate:yyyy-MM-dd}. Auto-enrolled {session.Data.TotalStudents} student(s).", ClientIpAddress);
            return CreatedAtAction(nameof(GetById), new { id = session.Data.Id }, new { Message = "İmtahan sessiyası uğurla yaradıldı.", Data = session });
        }

        [HttpPut("{id}")]
        [HasPermission("Exam.Update")]
        public async Task<IActionResult> Update(int id, [FromBody] ExamSessionUpdateDto dto)
        {
            var session = await _examSessionService.UpdateSessionAsync(id, dto);
            if (!session.Success) return NotFound(session.Message);

            await _logService.LogActivityAsync(CurrentUserId, CurrentUsername, "Update Exam Session",
                $"Updated exam session ID: {id}", ClientIpAddress);
            return Ok(new { Message = "İmtahan sessiyası uğurla yeniləndi.", Data = session });
        }

        [HttpDelete("{id}")]
        [HasPermission("Exam.Delete")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _examSessionService.DeleteSessionAsync(id);
            if (!result.Success) return NotFound(result.Message);

            await _logService.LogActivityAsync(CurrentUserId, CurrentUsername, "Delete Exam Session",
                $"Deleted exam session ID: {id}", ClientIpAddress);
            return Ok(new { Message = "İmtahan sessiyası uğurla silindi." });
        }

        // ─── EXAM RESULTS (öğrenci notları) ──────────────────────────────────

        [HttpGet("{sessionId}/results")]
        [HasPermission("Exam.View")]
        public async Task<IActionResult> GetResults(int sessionId)
        {
            int? filterAppUserId = IsStudent ? CurrentUserId : null;
            var results = await _examSessionService.GetResultsBySessionAsync(sessionId, filterAppUserId);
            return results.Success ? Ok(results.Data) : BadRequest(results.Message);
        }

        [HttpPut("{sessionId}/results/{resultId}")]
        [HasPermission("Exam.Update")]
        public async Task<IActionResult> UpdateResult(int sessionId, int resultId, [FromBody] ExamResultUpdateDto dto)
        {
            var result = await _examSessionService.UpdateResultScoreAsync(resultId, dto);
            if (!result.Success) return NotFound(result.Message);

            await _logService.LogActivityAsync(CurrentUserId, CurrentUsername, "Update Exam Result",
                $"Updated score for Result ID: {resultId} in Session ID: {sessionId} → Score: {dto.Score?.ToString() ?? "null"}", ClientIpAddress);
            return Ok(new { Message = "Qiymət uğurla qeyd edildi.", Data = result });
        }
    }
}


