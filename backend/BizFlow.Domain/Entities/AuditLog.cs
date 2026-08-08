using System;

namespace BizFlow.Domain.Entities
{
    /// <summary>
    /// Audit log entity for tracking all system actions.
    /// Essential for security and compliance.
    /// </summary>
    public class AuditLog
    {
        public Guid Id { get; set; }
        public string Action { get; set; } = string.Empty;
        public string EntityType { get; set; } = string.Empty;
        public string EntityId { get; set; } = string.Empty;
        public string? OldValues { get; set; }
        public string? NewValues { get; set; }
        public string? IpAddress { get; set; }
        public string? UserAgent { get; set; }
        public DateTime Timestamp { get; set; }
        
        // User who performed the action
        public Guid? UserId { get; set; }
        public User? User { get; set; }

        public AuditLog()
        {
            Id = Guid.NewGuid();
            Timestamp = DateTime.UtcNow;
        }
    }
}