using System;

namespace BizFlow.Domain.Entities
{
    /// <summary>
    /// Join entity for User-Role many-to-many relationship.
    /// </summary>
    public class UserRole
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public User User { get; set; } = null!;
        public Guid RoleId { get; set; }
        public Role Role { get; set; } = null!;
    }
}