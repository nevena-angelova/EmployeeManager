using EmployeeManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManager.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Employee> Employees { get; }
    DbSet<EmployeeLeave> EmployeeLeave { get; }
    DbSet<Project> Projects { get; }
    DbSet<ProjectMember> ProjectMembers { get; }
    DbSet<HourAllocation> HourAllocations { get; }
    DbSet<TimeEntry> TimeEntries { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
