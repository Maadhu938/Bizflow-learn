using System;
using System.Collections.Generic;

namespace BizFlow.Domain.Entities
{
    /// <summary>
    /// Quiz Question entity - individual questions in a quiz.
    /// </summary>
    public class QuizQuestion : BaseEntity
    {
        public string QuestionText { get; set; } = string.Empty;
        public string? QuestionType { get; set; }
        public string? Explanation { get; set; }
        public string? Hint { get; set; }
        public int? OrderIndex { get; set; }
        public int Points { get; set; } = 1;
        public bool IsActive { get; set; } = true;
        public bool IsRequired { get; set; } = true;
        public int? TimeLimit { get; set; }
        public string? Difficulty { get; set; }
        public string? Category { get; set; }
        public string? Tags { get; set; }
        public string? ImageUrl { get; set; }
        public string? VideoUrl { get; set; }
        public string? ReferenceMaterial { get; set; }
        public string? LearningObjective { get; set; }
        
        // Foreign keys
        public Guid CompanyId { get; set; }
        public Guid QuizId { get; set; }
        public Guid? CreatedById { get; set; }
        
        // Navigation properties
        public Company Company { get; set; } = null!;
        public Quiz Quiz { get; set; } = null!;
        public Employee? CreatedByEmployee { get; set; }
        public ICollection<QuizAnswer> Answers { get; set; } = new List<QuizAnswer>();
    }
}