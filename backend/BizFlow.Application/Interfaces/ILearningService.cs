using BizFlow.Application.DTOs;

namespace BizFlow.Application.Interfaces
{
    public interface ILearningService
    {
        // Learning Modules
        Task<IEnumerable<LearningModuleDto>> GetAllModulesAsync();
        Task<LearningModuleDto?> GetModuleByIdAsync(Guid id);
        Task<LearningModuleDto> CreateModuleAsync(CreateLearningModuleDto createDto, Guid companyId);
        Task<LearningModuleDto?> UpdateModuleAsync(Guid id, UpdateLearningModuleDto updateDto);
        Task<bool> DeleteModuleAsync(Guid id);
        Task<bool> PublishModuleAsync(Guid id);
        Task<bool> UnpublishModuleAsync(Guid id);

        // Learning Content
        Task<IEnumerable<LearningContentDto>> GetModuleContentsAsync(Guid moduleId);
        Task<LearningContentDto?> GetContentByIdAsync(Guid id);
        Task<LearningContentDto> CreateContentAsync(LearningContentDto createDto, Guid companyId);
        Task<LearningContentDto?> UpdateContentAsync(Guid id, LearningContentDto updateDto);
        Task<bool> DeleteContentAsync(Guid id);

        // Quizzes
        Task<IEnumerable<QuizDto>> GetModuleQuizzesAsync(Guid moduleId);
        Task<QuizDto?> GetQuizByIdAsync(Guid id);
        Task<QuizDto> CreateQuizAsync(QuizDto createDto, Guid companyId);
        Task<QuizDto?> UpdateQuizAsync(Guid id, QuizDto updateDto);
        Task<bool> DeleteQuizAsync(Guid id);
        Task<bool> PublishQuizAsync(Guid id);

        // Quiz Questions
        Task<IEnumerable<QuizQuestionDto>> GetQuizQuestionsAsync(Guid quizId);
        Task<QuizQuestionDto> AddQuestionAsync(Guid quizId, QuizQuestionDto questionDto);
        Task<QuizQuestionDto?> UpdateQuestionAsync(Guid id, QuizQuestionDto questionDto);
        Task<bool> DeleteQuestionAsync(Guid id);

        // Quiz Attempts
        Task<QuizAttemptDto> StartQuizAttemptAsync(Guid quizId, Guid userId);
        Task<QuizAttemptDto> SubmitQuizAttemptAsync(Guid attemptId, List<QuizResponseDto> responses);
        Task<IEnumerable<QuizAttemptDto>> GetUserAttemptsAsync(Guid userId, Guid? quizId = null);
        Task<QuizAttemptDto?> GetAttemptByIdAsync(Guid id);

        // Learning Progress
        Task<IEnumerable<LearningProgressDto>> GetUserProgressAsync(Guid userId);
        Task<LearningProgressDto?> GetModuleProgressAsync(Guid userId, Guid moduleId);
        Task UpdateContentProgressAsync(Guid userId, Guid contentId, int progressPercentage);
        Task CompleteModuleAsync(Guid userId, Guid moduleId);
    }
}
