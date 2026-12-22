using EmployeeManager.Domain.Common;

namespace EmployeeManager.Domain.Entities;

/// <summary>The hours of leave an employee has planned in one month, which they can't spend on projects.</summary>
public class EmployeeLeave : BaseEntity
{
    public Guid EmployeeId { get; set; }
    public Employee? Employee { get; set; }

    /// <summary>The first day of the month.</summary>
    public DateOnly Month { get; set; }

    /// <summary>Always positive: a month without leave has no row.</summary>
    public decimal Hours { get; set; }
}
