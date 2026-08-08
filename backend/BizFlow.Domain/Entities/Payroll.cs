using System;

namespace BizFlow.Domain.Entities
{
    /// <summary>
    /// Payroll entity - employee salary processing.
    /// </summary>
    public class Payroll : BaseEntity
    {
        public string PayrollNumber { get; set; } = string.Empty;
        public int Year { get; set; }
        public int Month { get; set; }
        public DateTime PayDate { get; set; }
        public DateTime PeriodStart { get; set; }
        public DateTime PeriodEnd { get; set; }
        public string? Status { get; set; } = "Draft";
        public string? Currency { get; set; } = "USD";
        
        // Earnings
        public decimal BasicSalary { get; set; }
        public decimal OvertimePay { get; set; }
        public decimal Bonus { get; set; }
        public decimal Allowances { get; set; }
        public decimal Commission { get; set; }
        public decimal OtherEarnings { get; set; }
        public decimal GrossSalary { get; set; }
        
        // Deductions
        public decimal Tax { get; set; }
        public decimal SocialSecurity { get; set; }
        public decimal HealthInsurance { get; set; }
        public decimal Pension { get; set; }
        public decimal LoanDeduction { get; set; }
        public decimal AdvanceDeduction { get; set; }
        public decimal OtherDeductions { get; set; }
        public decimal TotalDeductions { get; set; }
        
        // Net
        public decimal NetSalary { get; set; }
        
        // Attendance
        public int WorkingDays { get; set; }
        public int DaysWorked { get; set; }
        public int DaysAbsent { get; set; }
        public int LeaveDays { get; set; }
        public decimal OvertimeHours { get; set; }
        
        // Payment
        public string? PaymentMethod { get; set; }
        public string? BankName { get; set; }
        public string? BankAccountNumber { get; set; }
        public bool IsPaid { get; set; }
        public DateTime? PaidAt { get; set; }
        public string? Notes { get; set; }
        
        // Foreign keys
        public Guid CompanyId { get; set; }
        public Guid EmployeeId { get; set; }
        public Guid? ProcessedById { get; set; }
        
        // Navigation properties
        public Company Company { get; set; } = null!;
        public Employee Employee { get; set; } = null!;
        public Employee? ProcessedBy { get; set; }
    }
}