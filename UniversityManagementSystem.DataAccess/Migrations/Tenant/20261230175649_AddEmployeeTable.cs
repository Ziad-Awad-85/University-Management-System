using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UniversityManagementSystem.DataAccess.Migrations.Tenant;

/// <inheritdoc />
public partial class _20261230175649_AddEmployeeTable : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_AspNetUsers_Students_MemberId",
            table: "AspNetUsers");

        migrationBuilder.DropIndex(
            name: "IX_AspNetUsers_MemberId",
            table: "AspNetUsers");

        migrationBuilder.DropColumn(
            name: "MemberId",
            table: "AspNetUsers");

        migrationBuilder.AddColumn<Guid>(
            name: "UserId",
            table: "Students",
            type: "uniqueidentifier",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

        migrationBuilder.CreateTable(
            name: "Employees",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                FullName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                NationalID = table.Column<string>(type: "nvarchar(14)", maxLength: 14, nullable: false),
                Gender = table.Column<int>(type: "int", nullable: false),
                BirthDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                PhoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                EmployeeCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                HireDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                Salary = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Employees", x => x.Id);
                table.ForeignKey(
                    name: "FK_Employees_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Students_UserId",
            table: "Students",
            column: "UserId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Employees_EmployeeCode",
            table: "Employees",
            column: "EmployeeCode",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Employees_UserId",
            table: "Employees",
            column: "UserId",
            unique: true);

        migrationBuilder.AddForeignKey(
            name: "FK_Students_AspNetUsers_UserId",
            table: "Students",
            column: "UserId",
            principalTable: "AspNetUsers",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Students_AspNetUsers_UserId",
            table: "Students");

        migrationBuilder.DropTable(
            name: "Employees");

        migrationBuilder.DropIndex(
            name: "IX_Students_UserId",
            table: "Students");

        migrationBuilder.DropColumn(
            name: "UserId",
            table: "Students");

        migrationBuilder.AddColumn<Guid>(
            name: "MemberId",
            table: "AspNetUsers",
            type: "uniqueidentifier",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUsers_MemberId",
            table: "AspNetUsers",
            column: "MemberId",
            unique: true);

        migrationBuilder.AddForeignKey(
            name: "FK_AspNetUsers_Students_MemberId",
            table: "AspNetUsers",
            column: "MemberId",
            principalTable: "Students",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }
}
