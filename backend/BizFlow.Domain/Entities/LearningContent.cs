using System;

namespace BizFlow.Domain.Entities
{
    /// <summary>
    /// Learning Content entity - individual content items within a module.
    /// </summary>
    public class LearningContent : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string? ContentType { get; set; }
        public string? Content { get; set; }
        public string? HtmlContent { get; set; }
        public string? VideoUrl { get; set; }
        public string? AudioUrl { get; set; }
        public string? DocumentUrl { get; set; }
        public string? ImageUrl { get; set; }
        public string? ExternalUrl { get; set; }
        public int? OrderIndex { get; set; }
        public int? EstimatedDuration { get; set; }
        public string? Description { get; set; }
        public string? LearningPoints { get; set; }
        public string? KeyTerms { get; set; }
        public string? Examples { get; set; }
        public string? Exercises { get; set; }
        public string? References { get; set; }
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
    }
}