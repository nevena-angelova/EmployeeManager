namespace EmployeeManager.Application.Employees.Management;

/// <summary>The seniority levels an employee can have, from least to most senior. The staffing rules refer to them by these names.</summary>
public static class Seniorities
{
    public const string Junior = "Junior";
    public const string MidLevel = "Mid-level";
    public const string Senior = "Senior";
    public const string Lead = "Lead";
    public const string Principal = "Principal";
    public const string Executive = "Executive";

    public static IReadOnlyList<string> All { get; } = [Junior, MidLevel, Senior, Lead, Principal, Executive];
}
