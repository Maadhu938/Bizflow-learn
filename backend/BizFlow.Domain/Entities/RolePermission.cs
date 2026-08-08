using System;

namespace BizFlow.Domain.Entities
{
    /// <summary>
    /// Join entity for Role-Permission many-to-many relationship.
    /// </summary>
    public class RolePermission
    {
        public Guid Id { get; set; }
        public Guid RoleId { get; set; }
        public Role Role { get; set; } = null!;
        public Guid PermissionId { get; set; }
        public Permission Permission { get; set; } = null!;
    }
}