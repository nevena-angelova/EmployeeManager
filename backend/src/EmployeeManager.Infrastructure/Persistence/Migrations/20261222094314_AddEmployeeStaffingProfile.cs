using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeManager.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddEmployeeStaffingProfile : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "is_billable",
                table: "employees",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<string>(
                name: "seniority",
                table: "employees",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "Mid-level");

            migrationBuilder.AddColumn<List<string>>(
                name: "skills",
                table: "employees",
                type: "text[]",
                nullable: false,
                defaultValueSql: "'{}'");

            // The defaults above only fill in existing employees; new ones always get their values from the app.
            migrationBuilder.Sql(
                """
                ALTER TABLE employees
                    ALTER COLUMN is_billable DROP DEFAULT,
                    ALTER COLUMN seniority DROP DEFAULT,
                    ALTER COLUMN skills DROP DEFAULT;
                """);

            migrationBuilder.CreateTable(
                name: "employee_leave",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    employee_id = table.Column<Guid>(type: "uuid", nullable: false),
                    month = table.Column<DateOnly>(type: "date", nullable: false),
                    hours = table.Column<decimal>(type: "numeric(5,1)", precision: 5, scale: 1, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_employee_leave", x => x.id);
                    table.CheckConstraint("ck_employee_leave_hours_positive", "hours > 0");
                    table.CheckConstraint("ck_employee_leave_month_first_day", "extract(day from month) = 1");
                    table.ForeignKey(
                        name: "fk_employee_leave_employees_employee_id",
                        column: x => x.employee_id,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.AddCheckConstraint(
                name: "ck_employees_seniority",
                table: "employees",
                sql: "seniority IN ('Junior', 'Mid-level', 'Senior', 'Lead', 'Principal', 'Executive')");

            migrationBuilder.CreateIndex(
                name: "ix_employee_leave_employee_id_month",
                table: "employee_leave",
                columns: new[] { "employee_id", "month" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "employee_leave");

            migrationBuilder.DropCheckConstraint(
                name: "ck_employees_seniority",
                table: "employees");

            migrationBuilder.DropColumn(
                name: "is_billable",
                table: "employees");

            migrationBuilder.DropColumn(
                name: "seniority",
                table: "employees");

            migrationBuilder.DropColumn(
                name: "skills",
                table: "employees");
        }
    }
}
