using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace server.Migrations
{
    /// <inheritdoc />
    public partial class Policyseeding : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CoverageLimit",
                table: "Policies",
                newName: "DeductiblePaid");

            migrationBuilder.AlterColumn<string>(
                name: "PolicyNumber",
                table: "Policies",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<double>(
                name: "AnnualDeductible",
                table: "Policies",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "AnnualOutOfPocketMaximum",
                table: "Policies",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "CoinsuranceRate",
                table: "Policies",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.InsertData(
                table: "Policies",
                columns: new[] { "PolicyId", "AnnualDeductible", "AnnualOutOfPocketMaximum", "CoinsuranceRate", "DeductiblePaid", "EndsAt", "PolicyNumber", "StartedAt" },
                values: new object[,]
                {
                    { -2, 1000.0, 4000.0, 0.10000000000000001, 0.0, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "B202", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { -1, 2250.0, 5000.0, 0.0, 0.0, new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "A101", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Policies",
                keyColumn: "PolicyId",
                keyValue: -2);

            migrationBuilder.DeleteData(
                table: "Policies",
                keyColumn: "PolicyId",
                keyValue: -1);

            migrationBuilder.DropColumn(
                name: "AnnualDeductible",
                table: "Policies");

            migrationBuilder.DropColumn(
                name: "AnnualOutOfPocketMaximum",
                table: "Policies");

            migrationBuilder.DropColumn(
                name: "CoinsuranceRate",
                table: "Policies");

            migrationBuilder.RenameColumn(
                name: "DeductiblePaid",
                table: "Policies",
                newName: "CoverageLimit");

            migrationBuilder.AlterColumn<int>(
                name: "PolicyNumber",
                table: "Policies",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");
        }
    }
}
