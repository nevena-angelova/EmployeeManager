using EmployeeManager.Domain.Common;

namespace EmployeeManager.Domain.Entities;

public class Employee : BaseEntity
{
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string Email { get; set; }
    public required string JobTitle { get; set; }
    public DateOnly HireDate { get; set; }

    /// <summary>One of <c>Seniorities.All</c> in the Application layer, e.g. "Mid-level".</summary>
    public string Seniority { get; set; } = "Mid-level";

    /// <summary>Whether their hours can be billed to clients, i.e. whether they can be staffed on client projects.</summary>
    public bool IsBillable { get; set; } = true;

    /// <summary>What they can work on, e.g. "Angular" or "Microsoft Azure", as entered.</summary>
    public List<string> Skills { get; set; } = [];

    /// <summary>Hours of planned leave, one row per month.</summary>
    public ICollection<EmployeeLeave> Leave { get; set; } = [];

    /// <summary>Null for top-level managers who report to no one.</summary>
    public Guid? ManagerId { get; set; }
    public Employee? Manager { get; set; }
    public ICollection<Employee> DirectReports { get; set; } = [];
}
