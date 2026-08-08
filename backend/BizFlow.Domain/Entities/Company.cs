using System.Collections.Generic;

namespace BizFlow.Domain.Entities
{
    /// <summary>
    /// Company entity - the top-level organization unit.
    /// </summary>
    public class Company : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? LegalName { get; set; }
        public string? TaxId { get; set; }
        public string? RegistrationNumber { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }
        public string? PostalCode { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Website { get; set; }
        public string? LogoUrl { get; set; }
        public string? Currency { get; set; } = "USD";
        public string? TimeZone { get; set; } = "UTC";
        public bool IsActive { get; set; } = true;
        
        // Navigation properties
        public ICollection<Branch> Branches { get; set; } = new List<Branch>();
        public ICollection<Department> Departments { get; set; } = new List<Department>();
        public ICollection<Employee> Employees { get; set; } = new List<Employee>();
        public ICollection<Warehouse> Warehouses { get; set; } = new List<Warehouse>();
    }
}