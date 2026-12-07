# Meridian Works Ltd.

## Project Staffing and Hour Allocation Policy

| | |
|---|---|
| Document owner | People Operations |
| Applies to | All employees, managers and administrators |
| Version | 2.1 |
| Effective from | 1 December 2026 |
| Related system | EmployeeManager (Org chart, Projects, Hours) |

---

## 1. Purpose and Scope

1.1. This policy explains how Meridian Works plans and records the time that employees spend on internal projects. It covers who may create projects, who may be assigned to them, how monthly hours are planned (**allocations**), how daily hours are recorded (**time entries**) and how plans are compared with actual work.

1.2. The policy applies to every person in the company's reporting hierarchy, from the Chief Executive Officer to individual contributors.

1.3. All planning and recording described here is done in the EmployeeManager system. Plans or timesheets kept elsewhere (spreadsheets, e-mail, chat) are not official and are not used for reporting.

1.4. The policy separates two kinds of rules:

- **System rules** are enforced by EmployeeManager. A change that breaks a system rule cannot be saved.
- **Guidelines** are expected practice. The system does not block a change that breaks a guideline, but managers are accountable for following them and may be asked to explain exceptions.

Each rule below is marked either *(system rule)* or *(guideline)*.

---

## 2. Definitions

2.1. **Employee**: any person in the company's reporting hierarchy. Every employee has exactly one sign-in account, identified by their work e-mail address.

2.2. **Manager (line manager)**: the person an employee reports to directly. An employee with no manager is a top-level manager.

2.3. **Direct report**: an employee whose line manager is a given person.

2.4. **Team**: everyone in the hierarchy below a person who reports to a top-level manager. Teams are shown with their own line colour on the org chart.

2.5. **Project**: a named piece of work owned by one manager (the **project owner**), with a list of **members**.

2.6. **Allocation (planned hours)**: the number of hours a manager plans for one employee on one project in one calendar month.

2.7. **Time entry (logged hours)**: the number of hours an employee actually worked on one project on one day, recorded by the employee.

2.8. **Monthly capacity**: the number of hours available for project work in a calendar month (see section 6).

2.9. **Utilisation**: planned hours divided by monthly capacity, expressed as a percentage.

2.10. **Other hours**: hours an employee has on projects owned by managers other than their own line manager.

---

## 3. Roles and Responsibilities

3.1. Every employee has exactly one role in EmployeeManager: **Employee**, **Manager** or **Admin** *(system rule)*.

3.2. **Employees**

- see the projects they are a member of;
- see their own planned hours for each month ("My hours");
- log their own daily hours on their projects ("Daily hours");
- are responsible for keeping their time entries complete and accurate.

3.3. **Managers** have everything an Employee has, and in addition:

- create, edit and delete their own projects;
- choose project members from their direct reports;
- plan monthly hours for their direct reports on their own projects ("Team hours");
- review the yearly statistics of planned and logged hours for their team.

3.4. **Admins** manage employee records and accounts: they add employees, change job titles and managers, assign roles and remove employees who leave the company. Admins do not plan hours on other managers' projects.

3.5. Roles are assigned by an Admin and are **not** updated automatically when the hierarchy changes *(system rule)*. When an employee gains their first direct report, the Admin should give them the Manager role in the same change *(guideline)*. A new role takes effect the next time the person signs in.

3.6. An Admin cannot remove their own Admin role or delete their own account *(system rule)*. This keeps at least one person able to manage accounts.

---

## 4. Reporting Hierarchy

4.1. Each employee has at most one line manager. An employee cannot be their own manager *(system rule)*.

4.2. A manager cannot be moved under someone in their own team, because that would create a reporting loop *(system rule)*.

4.3. A manager who still has direct reports cannot be removed from the system. Their reports must first be reassigned to another manager *(system rule)*.

4.4. When an employee leaves the company and is removed, their project memberships, allocations and time entries are removed with them *(system rule)*. Managers should therefore export or review any figures they need for reporting **before** asking an Admin to remove the employee *(guideline)*.

---

## 5. Projects and Membership

5.1. **Who may create projects.** Only Managers may create projects. The manager who creates a project becomes its owner, and only the owner can edit or delete it *(system rule)*.

5.2. **Project names.** A project name must be unique among the projects of the same owner, ignoring upper and lower case. For example, one manager cannot have both "Payments API" and "payments api" *(system rule)*. Different owners may use the same name, but owners should avoid this to keep reports readable *(guideline)*.

5.3. **Description.** Every project should have a short description (one or two sentences) stating its goal *(guideline)*.

5.4. **Who may be added as a member.** A manager may only add their **own direct reports** as new members of their projects *(system rule)*. To involve someone from another team, the two managers agree on it and the person's own line manager runs that work as a project of their own.

5.5. **Members who change manager.** If a member is moved to a different line manager, they stay on the project until the owner removes them. The project then shows them as no longer being a direct report *(system rule)*. The owner should decide within **one month** of the move whether to keep the member, hand the work over, or remove them *(guideline)*.

5.6. **Removing a member.** When a member is removed from a project, their planned hours on that project are removed **from the current month onwards**. Planned hours for past months and all of their logged time entries are kept for reporting *(system rule)*.

5.7. **Deleting a project.** Deleting a project removes its memberships, allocations and time entries for all months *(system rule)*. Owners should only delete projects that were created by mistake. A finished project should stay in the system, and its members should simply receive no further allocations *(guideline)*.

5.8. **Recommended project size.** A project should normally have between two and eight members *(guideline)*. A single-member project is acceptable for short investigations of up to two months.

5.9. **Number of projects per person.** An employee should normally be a member of no more than **three** active projects at the same time, to limit context switching *(guideline)*.

---

## 6. Monthly Capacity

6.1. **Standard working day.** A standard working day is **8 hours**.

6.2. **Calculation.** Monthly capacity is calculated as:

> **Monthly capacity = 8 hours × number of weekdays (Monday to Friday) in the calendar month** *(system rule)*

Saturdays and Sundays are not counted. Public holidays are not deducted automatically; the capacity is the same for every employee in a given month.

6.3. **Examples.**

| Month | Weekdays | Monthly capacity |
|---|---|---|
| November 2026 | 21 | 168 h |
| December 2026 | 23 | 184 h |
| January 2027 | 21 | 168 h |
| February 2027 | 20 | 160 h |
| March 2027 | 23 | 184 h |

6.4. Capacity is per employee, not per project. All of an employee's planned hours in a month, on every project and from every manager, share the same capacity.

---

## 7. Planning Monthly Hours (Allocations)

7.1. **Who plans hours.** A manager plans hours only for their own direct reports and only on projects they own *(system rule)*.

7.2. **Project membership required.** Hours may only be planned for an employee on a project they are a member of. The only exception is that hours already planned for that employee and month can be kept or reduced after the person has left the project *(system rule)*.

7.3. **Units.** Planned hours are entered in steps of **half an hour** (0.5 h). Negative values are not allowed *(system rule)*. Valid examples: 0, 0.5, 12, 40.5. Invalid examples: 0.25, 7.3, −4.

7.4. **Zero hours.** Entering 0, or leaving a field empty, means the employee has no planned hours on that project for the month *(system rule)*.

7.5. **One value per project.** Each employee has at most one planned value per project per month *(system rule)*.

7.6. **Capacity limit.** For each employee, the **total planned hours in the month, including other hours planned by other managers, must not exceed the monthly capacity** *(system rule)*.

> Example: in December 2026 (capacity 184 h), Ethan Clarke has 40 h planned on another manager's project. His own manager can plan at most 184 − 40 = **144 h** for him across their own projects that month.

7.7. **Target utilisation.** Managers should aim to plan between **70% and 90%** of an employee's monthly capacity *(guideline)*. The remaining time covers meetings, support requests, learning and other work that is not tracked on projects.

| Month capacity | 70% | 90% |
|---|---|---|
| 160 h | 112 h | 144 h |
| 168 h | 117.5 h | 151 h |
| 184 h | 128.5 h | 165.5 h |

(Values are rounded down to the nearest half hour.)

7.8. **Planning above 90%.** Planning more than 90% of capacity for any employee is allowed by the system but should be an exception. When it happens for **two months in a row**, the manager should discuss the workload with their own line manager *(guideline)*.

7.9. **Planning below 50%.** If an employee has less than 50% of their capacity planned for a month, the manager should check whether the person can join another project or whether their time is spent on untracked work *(guideline)*.

7.10. **Single project share.** No single project should take more than **80%** of an employee's capacity in a month, unless the project is time-critical and the line manager has agreed to it *(guideline)*.

7.11. **Which months can be planned.** The current month and any future month can be planned and changed. **Past months are locked**: their planned hours are kept as a record and cannot be changed *(system rule)*. The current month is determined by the date in UTC.

7.12. **Planning deadline.** Allocations for the next month should be entered by the **25th day** of the current month, so that employees know their plan before the month starts *(guideline)*.

7.13. **Saving a month.** A manager saves the whole month for their team at once. Any value that is left out or set to zero removes that allocation *(system rule)*. If another person changed the same data at the same time, the save is refused and the manager must reload the month and enter the change again *(system rule)*.

---

## 8. Hours on Other Managers' Projects

8.1. An employee may be a member of projects owned by managers other than their line manager. This normally happens after a change of manager (see 5.5).

8.2. Hours planned by another manager are shown to the line manager as **other hours**. They count towards the employee's capacity (see 7.6), but the line manager cannot change them *(system rule)*.

8.3. When the total of other hours is more than **25%** of an employee's capacity, the line manager and the other project owner should agree, in writing, on how the employee's time is split for that month *(guideline)*.

8.4. If two managers' plans together would exceed an employee's capacity, the plan that is saved later is refused (see 7.6). The managers should resolve the conflict between themselves. If they cannot agree, it is escalated to their common manager higher in the hierarchy *(guideline)*.

---

## 9. Logging Daily Hours (Time Entries)

9.1. **Who logs hours.** Every employee logs their **own** hours. Managers do not log hours on behalf of their reports *(system rule)*.

9.2. **Which projects.** Hours may only be logged on projects the employee is a member of, or on a project they already have hours on for that day *(system rule)*.

9.3. **Units.** Hours are logged in steps of **half an hour**, and negative values are not allowed *(system rule)*. Each project can appear only once per day.

9.4. **Daily maximum.** The total logged for one day cannot exceed **24 hours** *(system rule)*. Logging more than **10 hours** on a single day should be rare and should be explained to the line manager *(guideline)*.

9.5. **Which days.** Hours can be logged for **today and any earlier day**. Future days cannot be logged *(system rule)*.

9.6. **Logging frequency.** Employees should log their hours **every working day**, and no later than the end of the next working day *(guideline)*. The Daily hours view flags past weekdays on which nothing has been logged.

9.7. **Corrections.** Employees can correct entries for earlier days themselves. Corrections to days in a month that has already ended should be made only with the line manager's agreement, because they change that month's reports *(guideline)*.

9.8. **Weekends.** Weekend work may be logged but is not part of the monthly capacity. Weekend work should be agreed in advance with the line manager *(guideline)*.

9.9. **Logged hours do not use capacity.** Logged hours are information about what really happened. They do **not** count towards the capacity limit in 7.6; only planned hours do *(system rule)*.

9.10. **Leaving a project.** Time entries are kept when an employee leaves a project or the project's members change *(system rule)*.

---

## 10. Comparing Planned and Logged Hours

10.1. For each month, EmployeeManager shows planned and logged hours side by side, both for each employee ("My hours") and for the manager's team ("Team hours").

10.2. **Variance.** The variance for an employee on a project in a month is:

> **Variance = logged hours − planned hours**
> **Variance % = variance ÷ planned hours × 100**

10.3. **Review threshold.** At the end of each month, managers should review every employee and project where the **absolute variance is more than 20%** of the planned hours, or more than **16 hours** *(guideline)*.

> Example: Hannah Lindqvist had 120 h planned on "Payments API" and logged 90 h. The variance is −30 h (−25%), so her manager should review it.

10.4. **Typical causes of variance** and the expected follow-up *(guideline)*:

| Observation | Likely cause | Expected action |
|---|---|---|
| Logged much lower than planned | Missing time entries, blocked work, untracked tasks | Remind the employee to complete entries; check for blockers |
| Logged much higher than planned | Under-estimated work, scope growth | Raise next month's plan or reduce scope |
| Hours logged on a project with no plan | Unplanned support or a forgotten allocation | Add an allocation for the next month if the work continues |
| Plan with no logged hours at all | Project paused or not started | Remove the allocation for the following months |

10.5. **Yearly statistics.** Managers can view a full calendar year of planned and logged hours for their direct reports, per month, per project and per person, compared with the team's capacity. Managers should review the yearly view at least **once per quarter** *(guideline)*.

---

## 11. Escalation

11.1. Workload and planning issues are escalated along the reporting hierarchy: employee → line manager → the line manager's manager → top-level manager *(guideline)*.

11.2. An employee should raise it with their line manager when:

- their planned hours for the month look unrealistic;
- they are asked to work on a project they are not a member of;
- they regularly log more than their planned hours.

11.3. A manager should escalate to their own manager when:

- an employee is planned above 90% of capacity for two months in a row (7.8);
- a capacity conflict with another manager cannot be resolved (8.4);
- a project's total logged hours differ from its plan by more than 20% for two months in a row (10.3).

---

## 12. Data Quality and Privacy

12.1. Planned and logged hours are used for planning and reporting only. They are not used on their own to assess individual performance *(guideline)*.

12.2. Employees can see their own plans and entries. Managers can see the plans and entries of their direct reports on the manager's projects. Admins manage employee records but do not change hours *(system rule)*.

12.3. Each piece of data is stored in exactly one place: hours in EmployeeManager, the hierarchy in the employee records. Reports should be produced from the system and not from copies *(guideline)*.

---

## 13. Frequently Asked Questions

**Q1. Can I plan 0.25 hours for someone?**
No. Planned and logged hours must be in steps of half an hour (7.3, 9.3).

**Q2. What is the maximum I can plan for one of my reports in February 2027?**
February 2027 has 20 weekdays, so capacity is 160 h. Subtract any other hours planned by other managers. The recommended maximum is 90%, i.e. 144 h in total (6.2, 7.6, 7.7).

**Q3. Can I correct last month's plan because it was wrong?**
No. Past months are locked (7.11). Explain the difference in the monthly review and adjust the current month instead.

**Q4. Can I add someone from another team to my project?**
Not directly. Only your direct reports can be added (5.4). Agree with their line manager instead (8.3).

**Q5. I logged hours on a project and then was removed from it. Are my hours lost?**
No. Time entries are kept (5.6, 9.10). Planned hours from the current month onwards are removed.

**Q6. Do my logged hours stop my manager from planning more for me?**
No. Only planned hours count towards capacity (9.9). If you consistently log more than planned, tell your manager (11.2).

**Q7. Can I log hours for tomorrow if I know I will work on a project?**
No. Future days cannot be logged (9.5).

**Q8. My manager changed. Who plans my hours now?**
Your new line manager plans your hours on their projects. You stay on your old manager's projects until that manager removes you, and those hours count as other hours for your new manager (5.5, 8.2).

**Q9. How often should I log my hours?**
Every working day, and at the latest by the end of the next working day (9.6).

**Q10. A manager left the company. What happens to their projects?**
A manager with direct reports cannot be removed until their reports are reassigned (4.3). When the manager's account is removed, their projects are removed with it, so the projects' data should be reviewed beforehand (4.4).

---

## 14. Changes to This Policy

14.1. This policy is maintained by People Operations and reviewed once a year, or whenever the planning rules in EmployeeManager change.

14.2. Version history:

| Version | Date | Change |
|---|---|---|
| 1.0 | 1 March 2026 | First version: projects and monthly allocations |
| 2.0 | 1 September 2026 | Added daily time entries and variance review |
| 2.1 | 1 December 2026 | Added yearly statistics and other-hours guidance |
