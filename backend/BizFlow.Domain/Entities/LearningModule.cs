using System;
using System.Collections.Generic;

namespace BizFlow.Domain.Entities
{
    /// <summary>
    /// Learning Module entity - educational modules for ERP training.
    /// </summary>
    public class LearningModule : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string? Code { get; set; }
        public string? Description { get; set; }
        public string? ShortDescription { get; set; }
        public string? ModuleType { get; set; }
        public string? Category { get; set; }
        public string? Difficulty { get; set; }
        public int? EstimatedDuration { get; set; }
        public int? OrderIndex { get; set; }
        public string? Icon { get; set; }
        public string? ThumbnailUrl { get; set; }
        public string? VideoUrl { get; set; }
        public string? Prerequisites { get; set; }
        public string? LearningObjectives { get; set; }
        public string? TargetAudience { get; set; }
        public string? BusinessContext { get; set; }
        public string? RealWorldApplication { get; set; }
        public string? CommonMistakes { get; set; }
        public string? BestPractices { get; set; }
        public string? KeyTakeaways { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsPublished { get; set; }
        public DateTime? PublishedAt { get; set; }
        public int TotalContentItems { get; set; }
        public int TotalQuizQuestions { get; set; }
        public decimal? PassingScore { get; set; } = 70;
        public int CompletionPoints { get; set; }
        
        // Foreign keys
        public Guid CompanyId { get; set; }
        public Guid? ParentModuleId { get; set; }
        public Guid? CreatedById { get; set; }
        
        // Navigation properties
        public Company Company { get; set; } = null!;
        public LearningModule? ParentModule { get; set; }
        public ICollection<LearningModule> SubModules { get; set; } = new List<LearningModule>();
        public Employee? CreatedByEmployee { get; set; }
        public ICollection<LearningContent> Contents { get; set; } = new List<LearningContent>();
        public ICollection<Quiz> Quizzes { get; set; } = new List<Quiz>();
        public ICollection<LearningProgress> LearningProgress { get; set; } = new List<LearningProgress>();
    }
}