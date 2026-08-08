using System;

namespace BizFlow.Domain.Entities
{
    /// <summary>
    /// Attendance entity - employee attendance records.
    /// </summary>
    public class Attendance : BaseEntity
    {
        public DateTime Date { get; set; }
        public TimeSpan? CheckIn { get; set; }
        public TimeSpan? CheckOut { get; set; }
        public TimeSpan? BreakStart { get; set; }
        public TimeSpan? BreakEnd { get; set; }
        public decimal? TotalHours { get; set; }
        public decimal? WorkingHours { get; set; }
        public decimal? OvertimeHours { get; set; }
        public string? Status { get; set; }
        public string? Notes { get; set; }
        public string? CheckInLocation { get; set; }
        public string? CheckOutLocation { get; set; }
        public string? CheckInDevice { get; set; }
        public string? CheckOutDevice { get; set; }
        public bool IsLate { get; set; }
        public bool IsEarlyDeparture { get; set; }
        public int? LateMinutes { get; set; }
        public int? EarlyDepartureMinutes { get; set; }
        
        // Foreign keys
        public Guid CompanyId { get; set; }
        public Guid EmployeeId { get; set; }
        public Guid? ShiftId { get; set; }
        
        // Navigation properties
        public Company Company { get; set; } = null!;
        public Employee Employee { get; set; } = null!;
    }
}