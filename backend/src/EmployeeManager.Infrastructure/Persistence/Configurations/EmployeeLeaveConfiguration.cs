using EmployeeManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EmployeeManager.Infrastructure.Persistence.Configurations;

public class EmployeeLeaveConfiguration : IEntityTypeConfiguration<EmployeeLeave>
{
    public void Configure(EntityTypeBuilder<EmployeeLeave> builder)
    {
        builder.ToTable("employee_leave", table =>
        {
            table.HasCheckConstraint("ck_employee_leave_hours_positive", "hours > 0");
            table.HasCheckConstraint("ck_employee_leave_month_first_day", "extract(day from month) = 1");
        });

        builder.Property(l => l.Hours).HasPrecision(5, 1);

        builder.HasIndex(l => new { l.EmployeeId, l.Month }).IsUnique();

        builder.HasOne(l => l.Employee)
            .WithMany(e => e.Leave)
            .HasForeignKey(l => l.EmployeeId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
