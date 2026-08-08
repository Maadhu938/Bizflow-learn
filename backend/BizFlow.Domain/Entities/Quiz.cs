using System;
using System.Collections.Generic;

namespace BizFlow.Domain.Entities
{
    /// <summary>
    /// Quiz entity - assessments for learning modules.
    /// </summary>
    public class Quiz : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Instructions { get; set; }
        public int? TimeLimit { get; set; }
        public int? AttemptsAllowed { get; set; }
        public decimal? PassingScore { get; set; } = 70;
        public bool ShowCorrectAnswers { get; set; } = true;
        public bool RandomizeQuestions { get; set; }
        public int TotalQuestions { get; set; }
        public int TotalPoints { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsRequired { get; set; } = true;
        public int CompletionPoints { get; set; }
        
        // Foreign keys
        public Guid CompanyId { get; set; }
        public Guid LearningModuleId { get; set; }
        public Guid? CreatedById { get; set; }
        
        // Navigation properties
        public Company Company { get; set; } = null!;
        public LearningModule LearningModule { get; set; } = null!;
        public Employee? CreatedByEmployee { get; set; }
        public ICollection<QuizQuestion> Questions { get; set; } = new List<QuizQuestion>();
        public ICollection<QuizAttempt> Attempts { get; set; } = new List<QuizAttempt>();
    }
}