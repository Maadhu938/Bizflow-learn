using BizFlow.Application.DTOs;
using BizFlow.Application.Interfaces;
using BizFlow.Domain.Entities;
using BizFlow.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BizFlow.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class LearningController : ControllerBase
    {
        private readonly ILearningService _learningService;
        private readonly IUnitOfWork _unitOfWork;

        public LearningController(ILearningService learningService, IUnitOfWork unitOfWork)
        {
            _learningService = learningService;
            _unitOfWork = unitOfWork;
        }

        private Guid? GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
                return null;
            return userId;
        }

        private async Task<Guid> GetUserCompanyIdAsync()
        {
            var userId = GetCurrentUserId();
            if (!userId.HasValue) return Guid.Empty;

            var user = await _unitOfWork.Repository<User>().GetByIdAsync(userId.Value);
            if (user?.EmployeeId.HasValue == true)
            {
                var employee = await _unitOfWork.Repository<Employee>().GetByIdAsync(user.EmployeeId.Value);
                return employee?.CompanyId ?? Guid.Empty;
            }

            return Guid.Empty;
        }

        // Learning Modules
        [HttpGet("modules")]
        public async Task<ActionResult<IEnumerable<LearningModuleDto>>> GetAllModules()
        {
            var modules = await _learningService.GetAllModulesAsync();
            return Ok(modules);
        }

        [HttpGet("modules/{id:guid}")]
        public async Task<ActionResult<LearningModuleDto>> GetModuleById(Guid id)
        {
            var module = await _learningService.GetModuleByIdAsync(id);
            if (module == null)
                return NotFound();
            return Ok(module);
        }

        [HttpPost("modules")]
        public async Task<ActionResult<LearningModuleDto>> CreateModule([FromBody] CreateLearningModuleDto createDto)
        {
            var companyId = await GetUserCompanyIdAsync();
            var module = await _learningService.CreateModuleAsync(createDto, companyId);
            return CreatedAtAction(nameof(GetModuleById), new { id = module.Id }, module);
        }

        [HttpPut("modules/{id:guid}")]
        public async Task<ActionResult<LearningModuleDto>> UpdateModule(Guid id, [FromBody] UpdateLearningModuleDto updateDto)
        {
            var module = await _learningService.UpdateModuleAsync(id, updateDto);
            if (module == null)
                return NotFound();
            return Ok(module);
        }

        [HttpDelete("modules/{id:guid}")]
        public async Task<IActionResult> DeleteModule(Guid id)
        {
            var result = await _learningService.DeleteModuleAsync(id);
            if (!result)
                return NotFound();
            return NoContent();
        }

        [HttpPost("modules/{id:guid}/publish")]
        public async Task<IActionResult> PublishModule(Guid id)
        {
            var result = await _learningService.PublishModuleAsync(id);
            if (!result)
                return NotFound();
            return NoContent();
        }

        // Quizzes
        [HttpGet("modules/{moduleId:guid}/quizzes")]
        public async Task<ActionResult<IEnumerable<QuizDto>>> GetModuleQuizzes(Guid moduleId)
        {
            var quizzes = await _learningService.GetModuleQuizzesAsync(moduleId);
            return Ok(quizzes);
        }

        [HttpGet("quizzes/{id:guid}")]
        public async Task<ActionResult<QuizDto>> GetQuizById(Guid id)
        {
            var quiz = await _learningService.GetQuizByIdAsync(id);
            if (quiz == null)
                return NotFound();
            return Ok(quiz);
        }

        [HttpPost("quizzes")]
        public async Task<ActionResult<QuizDto>> CreateQuiz([FromBody] QuizDto createDto)
        {
            var companyId = await GetUserCompanyIdAsync();
            var quiz = await _learningService.CreateQuizAsync(createDto, companyId);
            return CreatedAtAction(nameof(GetQuizById), new { id = quiz.Id }, quiz);
        }

        // Quiz Attempts
        [HttpPost("quizzes/{quizId:guid}/start")]
        public async Task<ActionResult<QuizAttemptDto>> StartQuizAttempt(Guid quizId, [FromQuery] Guid userId)
        {
            var attempt = await _learningService.StartQuizAttemptAsync(quizId, userId);
            return Ok(attempt);
        }

        [HttpPost("attempts/{attemptId:guid}/submit")]
        public async Task<ActionResult<QuizAttemptDto>> SubmitQuizAttempt(Guid attemptId, [FromBody] List<QuizResponseDto> responses)
        {
            var result = await _learningService.SubmitQuizAttemptAsync(attemptId, responses);
            return Ok(result);
        }

        // Learning Progress
        [HttpGet("progress/{userId:guid}")]
        public async Task<ActionResult<IEnumerable<LearningProgressDto>>> GetUserProgress(Guid userId)
        {
            var progress = await _learningService.GetUserProgressAsync(userId);
            return Ok(progress);
        }
    }
}
