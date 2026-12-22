using EmployeeManager.Application.Allocations;
using EmployeeManager.Application.Auth;
using EmployeeManager.Application.Employees.Management;
using EmployeeManager.Application.TimeEntries;
using EmployeeManager.Domain.Entities;
using EmployeeManager.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace EmployeeManager.Infrastructure.Persistence.Seeding;

/// <summary>
/// Seeds a sample org chart for local development, plus the roles, a sign-in account for every employee and a few
/// projects with this month's hours and the hours their members logged on the past five weekdays.
/// Each step is skipped if its data already exists.
/// </summary>
public static class DevelopmentDataSeeder
{
    /// <summary>The password of every seeded account. Development only.</summary>
    public const string DevelopmentPassword = "Passw0rd!";

    /// <summary>The seeded employee whose account is an Admin.</summary>
    public const string AdminEmail = "grace.turner@example.com";

    public static async Task SeedAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        var db = services.GetRequiredService<EmployeeManagerDbContext>();

        await SeedEmployeesAsync(db, cancellationToken);
        await SeedAdminEmployeeAsync(db, cancellationToken);
        await SeedRolesAsync(services.GetRequiredService<RoleManager<IdentityRole<Guid>>>());
        await SeedUsersAsync(db, services.GetRequiredService<UserManager<ApplicationUser>>(), cancellationToken);
        await SeedProjectsAsync(db, cancellationToken);
        await SeedAllocationsAsync(db, services.GetRequiredService<TimeProvider>(), cancellationToken);
        await SeedTimeEntriesAsync(db, services.GetRequiredService<TimeProvider>(), cancellationToken);
    }

    private static async Task SeedEmployeesAsync(EmployeeManagerDbContext db, CancellationToken cancellationToken)
    {
        if (await db.Employees.AnyAsync(cancellationToken))
        {
            return;
        }

        // Top level: CEO, with two directors who manage team leads.
        var ceo = Create("Margaret", "Hayes", "Chief Executive Officer", new DateOnly(2015, 3, 2), manager: null,
            Seniorities.Executive, false, ["Business strategy", "Client relationship management", "Budgeting and forecasting", "Contract negotiation", "Public speaking"]);

        var engineeringDirector = Create("Daniel", "Okafor", "Director of Engineering", new DateOnly(2017, 6, 12), ceo,
            Seniorities.Principal, true, ["Solution architecture", "C#", ".NET", "Microsoft Azure", "Technical estimation", "Code review", "Security reviews", "Cloud cost planning"]);
        var operationsDirector = Create("Sofia", "Marin", "Director of Operations", new DateOnly(2018, 1, 8), ceo,
            Seniorities.Principal, true, ["Project management", "Scrum", "Kanban", "Risk management", "Vendor management", "Budget tracking", "Stakeholder communication", "Jira", "Confluence"]);

        var backendLead = Create("Lucas", "Bennett", "Backend Team Lead", new DateOnly(2019, 4, 15), engineeringDirector,
            Seniorities.Lead, true, ["C#", "ASP.NET Core Web API", "Entity Framework Core", "PostgreSQL", "REST API design", "Payment integrations (Stripe, Adyen)", "OAuth 2.0 and OpenID Connect", "JWT authentication", "Webhooks"]);
        var frontendLead = Create("Priya", "Raman", "Frontend Team Lead", new DateOnly(2019, 9, 23), engineeringDirector,
            Seniorities.Lead, true, ["Angular", "TypeScript", "RxJS and signals", "Front-end architecture", "Accessibility (WCAG 2.2 AA)", "Web performance", "Design systems", "Vitest"]);
        var supportLead = Create("Tomas", "Novak", "Customer Support Lead", new DateOnly(2020, 2, 3), operationsDirector,
            Seniorities.Lead, true, ["Support operations", "Zendesk", "User training", "Help-centre writing", "Go-live and hypercare planning", "SLA management"]);

        Employee[] employees =
        [
            ceo,
            engineeringDirector,
            operationsDirector,
            backendLead,
            frontendLead,
            supportLead,
            Create("Ethan", "Clarke", "Backend Developer", new DateOnly(2021, 5, 10), backendLead,
            Seniorities.MidLevel, true, ["C#", ".NET", "PostgreSQL", "SQL query optimisation", "Reporting", "PDF and Excel exports", "Background jobs (Hangfire)", "E-mail notifications", "Docker", "GitHub Actions CI"]),
            Create("Hannah", "Lindqvist", "Backend Developer", new DateOnly(2022, 8, 1), backendLead,
            Seniorities.MidLevel, true, ["C#", "Python", "External API integrations", "Data import and ETL", "Azure Functions", "Azure Service Bus", "Elasticsearch", "pandas", "scikit-learn"]),
            Create("Omar", "Haddad", "QA Engineer", new DateOnly(2023, 3, 20), backendLead,
            Seniorities.MidLevel, true, ["Test planning", "Playwright", "API testing (Postman, xUnit)", "Load testing (k6)", "Regression testing", "User acceptance testing coordination"]),
            Create("Chloe", "Dubois", "Frontend Developer", new DateOnly(2021, 11, 15), frontendLead,
            Seniorities.Senior, true, ["Angular", "TypeScript", "Reactive forms", "Dashboards and charts (D3.js, Chart.js)", "Internationalisation (i18n)", "SCSS", "Responsive web design", "Progressive web apps"]),
            Create("Kenji", "Watanabe", "UI/UX Designer", new DateOnly(2022, 2, 7), frontendLead,
            Seniorities.MidLevel, true, ["UI design", "UX research", "Wireframing", "Prototyping in Figma", "Design systems", "Mobile app design", "Usability testing"]),
            Create("Isabel", "Costa", "Support Specialist", new DateOnly(2022, 6, 13), supportLead,
            Seniorities.MidLevel, true, ["Client onboarding", "User documentation", "User acceptance testing support", "Zendesk", "Spanish", "Portuguese"]),
            Create("Liam", "O'Connor", "Support Specialist", new DateOnly(2023, 9, 4), supportLead,
            Seniorities.Junior, true, ["Technical support", "Bug reproduction", "SQL basics", "Production monitoring", "Release notes", "Help-centre articles"]),
            Create("Amara", "Nwosu", "Office Administrator", new DateOnly(2021, 1, 18), operationsDirector,
            Seniorities.MidLevel, false, ["Office management", "Procurement", "Travel booking", "Event organisation"]),
            Create("Felix", "Weber", "Executive Assistant", new DateOnly(2020, 10, 5), ceo,
            Seniorities.MidLevel, false, ["Calendar management", "Meeting minutes", "Business correspondence"]),
        ];

        db.Employees.AddRange(employees);
        await db.SaveChangesAsync(cancellationToken);
    }

    /// <summary>Adds the admin under the CEO. A separate step so existing development databases get her too.</summary>
    private static async Task SeedAdminEmployeeAsync(EmployeeManagerDbContext db, CancellationToken cancellationToken)
    {
        if (await db.Employees.AnyAsync(e => e.Email == AdminEmail, cancellationToken))
        {
            return;
        }

        var ceo = await db.Employees.FirstOrDefaultAsync(e => e.ManagerId == null, cancellationToken);
        var admin = Create("Grace", "Turner", "People Operations Administrator", new DateOnly(2019, 7, 1), ceo,
            Seniorities.Senior, false, ["Recruitment", "Employee onboarding", "HR policies", "Payroll coordination"]);

        db.Employees.Add(admin);
        await db.SaveChangesAsync(cancellationToken);
    }

    private static async Task SeedRolesAsync(RoleManager<IdentityRole<Guid>> roleManager)
    {
        foreach (var role in Roles.All)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                ThrowIfFailed(await roleManager.CreateAsync(new IdentityRole<Guid>(role)));
            }
        }
    }

    /// <summary>Gives every employee without an account one: the admin as Admin, anyone else with direct reports as Manager.</summary>
    private static async Task SeedUsersAsync(
        EmployeeManagerDbContext db,
        UserManager<ApplicationUser> userManager,
        CancellationToken cancellationToken)
    {
        var employees = await db.Employees
            .Where(e => !db.Users.Any(u => u.EmployeeId == e.Id))
            .Select(e => new { e.Id, e.Email, HasDirectReports = e.DirectReports.Any() })
            .ToListAsync(cancellationToken);

        foreach (var employee in employees)
        {
            var user = new ApplicationUser
            {
                UserName = employee.Email,
                Email = employee.Email,
                EmailConfirmed = true,
                EmployeeId = employee.Id,
            };

            ThrowIfFailed(await userManager.CreateAsync(user, DevelopmentPassword));
            var role = employee.Email == AdminEmail ? Roles.Admin : Roles.ForEmployee(employee.HasDirectReports);
            ThrowIfFailed(await userManager.AddToRoleAsync(user, role));
        }
    }

    /// <summary>Gives a few managers a project staffed from their direct reports. Owners or members missing from the data are left out.</summary>
    private static async Task SeedProjectsAsync(EmployeeManagerDbContext db, CancellationToken cancellationToken)
    {
        if (await db.Projects.AnyAsync(cancellationToken))
        {
            return;
        }

        var employeeIds = await db.Employees.ToDictionaryAsync(e => e.Email, e => e.Id, cancellationToken);

        (string Name, string Description, string Owner, string[] Members)[] projects =
        [
            ("Annual planning", "Set next year's goals and budget.", "margaret.hayes", ["daniel.okafor", "sofia.marin"]),
            ("Payments API", "Move card payments to the new provider.", "lucas.bennett", ["ethan.clarke", "hannah.lindqvist"]),
            ("Design system refresh", "Update the shared components and colours.", "priya.raman", ["chloe.dubois", "kenji.watanabe"]),
        ];

        foreach (var (name, description, owner, members) in projects)
        {
            if (!employeeIds.TryGetValue($"{owner}@example.com", out var ownerId))
            {
                continue;
            }

            db.Projects.Add(new Project
            {
                Name = name,
                Description = description,
                OwnerId = ownerId,
                Members = members
                    .Where(m => employeeIds.ContainsKey($"{m}@example.com"))
                    .Select(m => new ProjectMember { EmployeeId = employeeIds[$"{m}@example.com"] })
                    .ToList(),
            });
        }

        await db.SaveChangesAsync(cancellationToken);
    }

    /// <summary>Gives every seeded project member some hours on it this month.</summary>
    private static async Task SeedAllocationsAsync(
        EmployeeManagerDbContext db,
        TimeProvider timeProvider,
        CancellationToken cancellationToken)
    {
        if (await db.HourAllocations.AnyAsync(cancellationToken))
        {
            return;
        }

        var month = AllocationMonth.Current(timeProvider);
        var members = await db.ProjectMembers
            .OrderBy(m => m.Project!.Name)
            .ThenBy(m => m.Employee!.FirstName)
            .Select(m => new { m.ProjectId, m.EmployeeId })
            .ToListAsync(cancellationToken);

        decimal[] hours = [80, 60, 120, 40.5m];
        db.HourAllocations.AddRange(members.Select((m, index) => new HourAllocation
        {
            ProjectId = m.ProjectId,
            EmployeeId = m.EmployeeId,
            Month = month,
            Hours = hours[index % hours.Length],
        }));

        await db.SaveChangesAsync(cancellationToken);
    }

    /// <summary>Logs some hours on each seeded project for its members on the five weekdays before today.</summary>
    private static async Task SeedTimeEntriesAsync(
        EmployeeManagerDbContext db,
        TimeProvider timeProvider,
        CancellationToken cancellationToken)
    {
        if (await db.TimeEntries.AnyAsync(cancellationToken))
        {
            return;
        }

        var today = TimeEntryDay.Today(timeProvider);
        var days = Enumerable.Range(1, 7)
            .Select(offset => today.AddDays(-offset))
            .Where(day => day.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday))
            .Take(5)
            .ToList();
        var members = await db.ProjectMembers
            .OrderBy(m => m.Project!.Name)
            .ThenBy(m => m.Employee!.FirstName)
            .Select(m => new { m.ProjectId, m.EmployeeId })
            .ToListAsync(cancellationToken);

        // At most 4h per project, so someone on a few projects still fits in a day.
        decimal[] hours = [4, 3.5m, 2, 4, 1.5m, 3];
        db.TimeEntries.AddRange(members.SelectMany((m, index) => days.Select((day, dayIndex) => new TimeEntry
        {
            ProjectId = m.ProjectId,
            EmployeeId = m.EmployeeId,
            Date = day,
            Hours = hours[(index + dayIndex) % hours.Length],
        })));

        await db.SaveChangesAsync(cancellationToken);
    }

    private static void ThrowIfFailed(IdentityResult result)
    {
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                "Seeding failed: " + string.Join("; ", result.Errors.Select(e => e.Description)));
        }
    }

    private static Employee Create(
        string firstName,
        string lastName,
        string jobTitle,
        DateOnly hireDate,
        Employee? manager,
        string seniority,
        bool isBillable,
        List<string> skills) =>
        new()
        {
            FirstName = firstName,
            LastName = lastName,
            Email = $"{firstName}.{lastName}".Replace("'", "").ToLowerInvariant() + "@example.com",
            JobTitle = jobTitle,
            HireDate = hireDate,
            Manager = manager,
            Seniority = seniority,
            IsBillable = isBillable,
            Skills = skills,
        };
}
