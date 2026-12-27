using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UniversityManagementSystem.DataAccess.Migrations.Tenant;

/// <inheritdoc />
public partial class _20261225113323_AddMemberIdColumnToApplicationUserAndAddStudentInformation : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Students_AspNetUsers_UserId",
            table: "Students");

        migrationBuilder.DropIndex(
            name: "IX_Students_UserId",
            table: "Students");

        migrationBuilder.DropColumn(
            name: "UserId",
            table: "Students");

        migrationBuilder.AlterColumn<string>(
            name: "StudentCode",
            table: "Students",
            type: "nvarchar(20)",
            maxLength: 20,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(50)",
            oldMaxLength: 50);

        migrationBuilder.AddColumn<string>(
            name: "Address",
            table: "Students",
            type: "nvarchar(200)",
            maxLength: 200,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<DateTime>(
            name: "BirthDate",
            table: "Students",
            type: "datetime2",
            nullable: false,
            defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

        migrationBuilder.AddColumn<string>(
            name: "Email",
            table: "Students",
            type: "nvarchar(100)",
            maxLength: 100,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<int>(
            name: "Gender",
            table: "Students",
            type: "int",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<string>(
            name: "GuardianName",
            table: "Students",
            type: "nvarchar(200)",
            maxLength: 200,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "GuardianPhone",
            table: "Students",
            type: "nvarchar(20)",
            maxLength: 20,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "NationalID",
            table: "Students",
            type: "nvarchar(14)",
            maxLength: 14,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "Nationality",
            table: "Students",
            type: "nvarchar(50)",
            maxLength: 50,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "PhoneNumber",
            table: "Students",
            type: "nvarchar(20)",
            maxLength: 20,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "Religion",
            table: "Students",
            type: "nvarchar(50)",
            maxLength: 50,
            nullable: false,
            defaultValue: "");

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

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_AspNetUsers_Students_MemberId",
            table: "AspNetUsers");

        migrationBuilder.DropIndex(
            name: "IX_AspNetUsers_MemberId",
            table: "AspNetUsers");

        migrationBuilder.DropColumn(
            name: "Address",
            table: "Students");

        migrationBuilder.DropColumn(
            name: "BirthDate",
            table: "Students");

        migrationBuilder.DropColumn(
            name: "Email",
            table: "Students");

        migrationBuilder.DropColumn(
            name: "Gender",
            table: "Students");

        migrationBuilder.DropColumn(
            name: "GuardianName",
            table: "Students");

        migrationBuilder.DropColumn(
            name: "GuardianPhone",
            table: "Students");

        migrationBuilder.DropColumn(
            name: "NationalID",
            table: "Students");

        migrationBuilder.DropColumn(
            name: "Nationality",
            table: "Students");

        migrationBuilder.DropColumn(
            name: "PhoneNumber",
            table: "Students");

        migrationBuilder.DropColumn(
            name: "Religion",
            table: "Students");

        migrationBuilder.DropColumn(
            name: "MemberId",
            table: "AspNetUsers");

        migrationBuilder.AlterColumn<string>(
            name: "StudentCode",
            table: "Students",
            type: "nvarchar(50)",
            maxLength: 50,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(20)",
            oldMaxLength: 20);

        migrationBuilder.AddColumn<Guid>(
            name: "UserId",
            table: "Students",
            type: "uniqueidentifier",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

        migrationBuilder.CreateIndex(
            name: "IX_Students_UserId",
            table: "Students",
            column: "UserId",
            unique: true);

        migrationBuilder.AddForeignKey(
            name: "FK_Students_AspNetUsers_UserId",
            table: "Students",
            column: "UserId",
            principalTable: "AspNetUsers",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }
}
