namespace BizFlow.Application.DTOs
{
    public class LearningModuleDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Category { get; set; }
        public string DifficultyLevel { get; set; } = "Beginner";
        public int EstimatedDurationMinutes { get; set; }
        public string? ThumbnailUrl { get; set; }
        public bool IsPublished { get; set; }
        public int OrderIndex { get; set; }
        public DateTime? PublishedAt { get; set; }
        public int ContentCount { get; set; }
        public int QuizCount { get; set; }
    }

    public class CreateLearningModuleDto
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Category { get; set; }
        public string DifficultyLevel { get; set; } = "Beginner";
        public int EstimatedDurationMinutes { get; set; }
        public string? ThumbnailUrl { get; set; }
        public int OrderIndex { get; set; }
    }

    public class UpdateLearningModuleDto
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Category { get; set; }
        public string DifficultyLevel { get; set; } = "Beginner";
        public int EstimatedDurationMinutes { get; set; }
        public string? ThumbnailUrl { get; set; }
        public bool IsPublished { get; set; }
        public int OrderIndex { get; set; }
    }

    public class LearningContentDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string ContentType { get; set; } = "Video";
        public string? ContentUrl { get; set; }
        public string? TextContent { get; set; }
        public int DurationMinutes { get; set; }
        public int OrderIndex { get; set; }
        public bool IsRequired { get; set; }
        public Guid LearningModuleId { get; set; }
    }

    public class QuizDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int TimeLimitMinutes { get; set; }
        public int PassingScore { get; set; }
        public int MaxAttempts { get; set; }
        public bool ShuffleQuestions { get; set; }
        public bool IsPublished { get; set; }
        public Guid LearningModuleId { get; set; }
        public int QuestionCount { get; set; }
    }

    public class QuizQuestionDto
    {
        public Guid Id { get; set; }
        public string QuestionText { get; set; } = string.Empty;
        public string QuestionType { get; set; } = "MultipleChoice";
        public int Points { get; set; }
        public int OrderIndex { get; set; }
        public string? Explanation { get; set; }
        public List<QuizAnswerDto> Answers { get; set; } = new();
    }

    public class QuizAnswerDto
    {
        public Guid Id { get; set; }
        public string AnswerText { get; set; } = string.Empty;
        public bool IsCorrect { get; set; }
        public int OrderIndex { get; set; }
    }

    public class QuizAttemptDto
    {
        public Guid Id { get; set; }
        public Guid QuizId { get; set; }
        public string QuizTitle { get; set; } = string.Empty;
        public DateTime StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public int Score { get; set; }
        public int TotalPoints { get; set; }
        public bool IsPassed { get; set; }
        public int AttemptNumber { get; set; }
        public string Status { get; set; } = "InProgress";
    }

    public class LearningProgressDto
    {
        public Guid Id { get; set; }
        public Guid LearningModuleId { get; set; }
        public string ModuleTitle { get; set; } = string.Empty;
        public string Status { get; set; } = "NotStarted";
        public int ProgressPercentage { get; set; }
        public DateTime? StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public int TimeSpentMinutes { get; set; }
    }

    public class QuizResponseDto
    {
        public Guid QuizQuestionId { get; set; }
        public List<Guid> SelectedAnswerIds { get; set; } = new();
        public string? TextResponse { get; set; }
    }
}
