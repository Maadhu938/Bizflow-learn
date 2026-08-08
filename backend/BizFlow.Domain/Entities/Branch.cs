using System;
using System.Collections.Generic;

namespace BizFlow.Domain.Entities
{
    /// <summary>
    /// Branch entity - represents company branches/locations.
    /// </summary>
    public class Branch : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? Code { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }
        public string? PostalCode { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsHeadOffice { get; set; }
        
        // Foreign keys
        public Guid CompanyId { get; set; }
        
        // Navigation properties
        public Company Company { get; set; } = null!;
        public ICollection<Employee> Employees { get; set; } = new List<Employee>();
        public ICollection<Warehouse> Warehouses { get; set; } = new List<Warehouse>();
    }
}