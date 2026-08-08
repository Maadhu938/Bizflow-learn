using System.Collections.Generic;

namespace BizFlow.Domain.Entities
{
    /// <summary>
    /// Permission entity for granular access control.
    /// </summary>
    public class Permission : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Resource { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        
        // Navigation properties
        public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
    }
}