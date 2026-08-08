using System;

namespace BizFlow.Domain.Entities
{
    /// <summary>
    /// Quiz Answer entity - possible answers for quiz questions.
    /// </summary>
    public class QuizAnswer : BaseEntity
    {
        public string AnswerText { get; set; } = string.Empty;
        public bool IsCorrect { get; set; }
        public int? OrderIndex { get; set; }
        public string? Explanation { get; set; }
        public bool IsActive { get; set; } = true;
        
        // Foreign keys
        public Guid CompanyId { get; set; }
        public Guid QuizQuestionId { get; set; }
        
        // Navigation properties
        public Company Company { get; set; } = null!;
        public QuizQuestion QuizQuestion { get; set; } = null!;
    }
}