using System;

namespace BizFlow.Domain.Entities
{
    /// <summary>
    /// Learning Progress entity - tracks user progress through learning modules.
    /// </summary>
    public class LearningProgress
    {
        public Guid Id { get; set; }
        public string? Status { get; set; } = "NotStarted";
        public int ProgressPercent { get; set; }
        public int CompletedContentItems { get; set; }
        public int TotalContentItems { get; set; }
        public int CompletedQuizzes { get; set; }
        public int TotalQuizzes { get; set; }
        public int Score { get; set; }
        public decimal AverageScore { get; set; }
        public int PointsEarned { get; set; }
        public int TimeSpent { get; set; }
        public DateTime? StartedAt { get; set; }
        public DateTime? LastAccessedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public bool IsCompleted { get; set; }
        public bool IsPassed { get; set; }
        public string? CertificateUrl { get; set; }
        public bool CertificateIssued { get; set; }
        public DateTime? CertificateIssuedAt { get; set; }
        public string? Notes { get; set; }
        public string? CurrentContentId { get; set; }
        
        // Foreign keys
        public Guid CompanyId { get; set; }
        public Guid LearningModuleId { get; set; }
        public Guid UserId { get; set; }
        
        // Navigation properties
        public Company Company { get; set; } = null!;
        public LearningModule LearningModule { get; set; } = null!;
        public User User { get; set; } = null!;

        public LearningProgress()
        {
            Id = Guid.NewGuid();
        }
    }
}