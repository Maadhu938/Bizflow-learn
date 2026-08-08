using System;

namespace BizFlow.Domain.Entities
{
    /// <summary>
    /// Performance Review entity - employee performance evaluations.
    /// </summary>
    public class PerformanceReview : BaseEntity
    {
        public string ReviewNumber { get; set; } = string.Empty;
        public int Year { get; set; }
        public string? ReviewPeriod { get; set; }
        public DateTime ReviewDate { get; set; }
        public DateTime? SelfAssessmentDate { get; set; }
        public DateTime? ManagerAssessmentDate { get; set; }
        public string? Status { get; set; } = "Draft";
        
        // Ratings (1-5 scale)
        public int? JobKnowledgeRating { get; set; }
        public int? QualityOfWorkRating { get; set; }
        public int? ProductivityRating { get; set; }
        public int? CommunicationRating { get; set; }
        public int? TeamworkRating { get; set; }
        public int? InitiativeRating { get; set; }
        public int? DependabilityRating { get; set; }
        public int? AttendanceRating { get; set; }
        public decimal? OverallRating { get; set; }
        public string? RatingCategory { get; set; }
        
        // Comments
        public string? EmployeeComments { get; set; }
        public string? ManagerComments { get; set; }
        public string? Strengths { get; set; }
        public string? AreasForImprovement { get; set; }
        public string? Goals { get; set; }
        public string? DevelopmentPlan { get; set; }
        public string? TrainingNeeds { get; set; }
        public string? PromotionRecommendation { get; set; }
        public string? SalaryRecommendation { get; set; }
        public string? Notes { get; set; }
        
        // Signatures
        public bool EmployeeSigned { get; set; }
        public DateTime? EmployeeSignedAt { get; set; }
        public bool ManagerSigned { get; set; }
        public DateTime? ManagerSignedAt { get; set; }
        public bool HrSigned { get; set; }
        public DateTime? HrSignedAt { get; set; }
        
        // Foreign keys
        public Guid CompanyId { get; set; }
        public Guid EmployeeId { get; set; }
        public Guid? ReviewerId { get; set; }
        public Guid? HrReviewerId { get; set; }
        
        // Navigation properties
        public Company Company { get; set; } = null!;
        public Employee Employee { get; set; } = null!;
        public Employee? Reviewer { get; set; }
        public Employee? HrReviewer { get; set; }
    }
}