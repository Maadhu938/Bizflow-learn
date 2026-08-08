using System;
using System.Collections.Generic;

namespace BizFlow.Domain.Entities
{
    /// <summary>
    /// Quiz Attempt entity - records of user quiz attempts.
    /// </summary>
    public class QuizAttempt : BaseEntity
    {
        public DateTime StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public DateTime? SubmittedAt { get; set; }
        public int? TimeSpent { get; set; }
        public int TotalQuestions { get; set; }
        public int AnsweredQuestions { get; set; }
        public int CorrectAnswers { get; set; }
        public int IncorrectAnswers { get; set; }
        public int SkippedQuestions { get; set; }
        public int Score { get; set; }
        public decimal ScorePercent { get; set; }
        public decimal? PassingScore { get; set; }
        public bool IsPassed { get; set; }
        public string? Status { get; set; }
        public int AttemptNumber { get; set; }
        public string? Feedback { get; set; }
        public string? Notes { get; set; }
        public string? CertificateUrl { get; set; }
        public bool CertificateIssued { get; set; }
        public DateTime? CertificateIssuedAt { get; set; }
        
        // Foreign keys
        public Guid CompanyId { get; set; }
        public Guid QuizId { get; set; }
        public Guid UserId { get; set; }
        public Guid? LearningModuleId { get; set; }
        
        // Navigation properties
        public Company Company { get; set; } = null!;
        public Quiz Quiz { get; set; } = null!;
        public User User { get; set; } = null!;
        public LearningModule? LearningModule { get; set; }
        public ICollection<QuizResponse> Responses { get; set; } = new List<QuizResponse>();
    }
}