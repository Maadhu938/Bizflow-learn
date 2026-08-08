using System;

namespace BizFlow.Domain.Entities
{
    /// <summary>
    /// Quiz Response entity - individual answers in a quiz attempt.
    /// </summary>
    public class QuizResponse
    {
        public Guid Id { get; set; }
        public string? SelectedAnswer { get; set; }
        public string? SelectedAnswerIds { get; set; }
        public string? TextResponse { get; set; }
        public bool IsCorrect { get; set; }
        public int? PointsEarned { get; set; }
        public int? TimeSpent { get; set; }
        public DateTime? AnsweredAt { get; set; }
        public bool IsFlagged { get; set; }
        public string? Notes { get; set; }
        
        // Foreign keys
        public Guid QuizAttemptId { get; set; }
        public Guid QuizQuestionId { get; set; }
        public Guid? SelectedQuizAnswerId { get; set; }
        
        // Navigation properties
        public QuizAttempt QuizAttempt { get; set; } = null!;
        public QuizQuestion QuizQuestion { get; set; } = null!;
        public QuizAnswer? SelectedQuizAnswer { get; set; }

        public QuizResponse()
        {
            Id = Guid.NewGuid();
        }
    }
}