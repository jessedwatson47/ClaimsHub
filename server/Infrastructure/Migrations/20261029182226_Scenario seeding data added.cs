using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace server.Migrations
{
    /// <inheritdoc />
    public partial class Scenarioseedingdataadded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeductiblePaid",
                table: "Policies");

            migrationBuilder.AlterColumn<decimal>(
                name: "CoinsuranceRate",
                table: "Policies",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(double),
                oldType: "float");

            migrationBuilder.AlterColumn<decimal>(
                name: "AnnualOutOfPocketMaximum",
                table: "Policies",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(double),
                oldType: "float");

            migrationBuilder.AlterColumn<decimal>(
                name: "AnnualDeductible",
                table: "Policies",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(double),
                oldType: "float");

            migrationBuilder.AddColumn<decimal>(
                name: "DeductibleMet",
                table: "Policies",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "AllowedAmount",
                table: "Claims",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "BilledAmount",
                table: "Claims",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateTable(
                name: "Scenarios",
                columns: table => new
                {
                    ScenarioId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ScenarioTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ScenarioDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OccurredAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    BilledAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AllowedAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DeductibleMet = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    OutOfPocketSpent = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PolicyId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Scenarios", x => x.ScenarioId);
                    table.ForeignKey(
                        name: "FK_Scenarios_Policies_PolicyId",
                        column: x => x.PolicyId,
                        principalTable: "Policies",
                        principalColumn: "PolicyId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "Policies",
                keyColumn: "PolicyId",
                keyValue: -2,
                columns: new[] { "AnnualDeductible", "AnnualOutOfPocketMaximum", "CoinsuranceRate", "DeductibleMet" },
                values: new object[] { 1000m, 4000m, 0.10m, 0m });

            migrationBuilder.UpdateData(
                table: "Policies",
                keyColumn: "PolicyId",
                keyValue: -1,
                columns: new[] { "AnnualDeductible", "AnnualOutOfPocketMaximum", "CoinsuranceRate", "DeductibleMet" },
                values: new object[] { 2250m, 5000m, 0.00m, 0m });

            migrationBuilder.InsertData(
                table: "Scenarios",
                columns: new[] { "ScenarioId", "AllowedAmount", "BilledAmount", "DeductibleMet", "Email", "FirstName", "LastName", "OccurredAt", "OutOfPocketSpent", "PolicyId", "ScenarioDescription", "ScenarioTitle" },
                values: new object[,]
                {
                    { 1, 600m, 900m, 0m, "crazyfrog25@example.com", "Kermit", "Dafrog", new DateTime(2026, 6, 15, 14, 0, 0, 0, DateTimeKind.Utc), 0m, -1, "Case where the member is below thh deductible threshold.", "Below deductible" },
                    { 2, 1000m, 1500m, 1750m, "bigfan47@example.com", "Isaiah", "Rashad", new DateTime(2026, 6, 15, 14, 0, 0, 0, DateTimeKind.Utc), 1750m, -1, "Case where the member is crossing the deductible threshold.", "Exceeding deductible" },
                    { 3, 1000m, 1500m, 1000m, "kingmezi@example.com", "Mezi", "Koning", new DateTime(2025, 6, 15, 14, 0, 0, 0, DateTimeKind.Utc), 1200m, -2, "Case where the member has already met the deductible.", "Deductible already met" },
                    { 4, 2000m, 2800m, 1000m, "smallfish99@example.com", "Aaron", "Piscitello", new DateTime(2025, 6, 15, 14, 0, 0, 0, DateTimeKind.Utc), 3950m, -2, "Case where the member is near crossing the out-of-pocket maximum threshold.", "Near out-of-pocket maximum" },
                    { 5, 1000m, 1500m, 1000m, "salmonman1992@example.com", "Bart", "Salmone", new DateTime(2026, 6, 15, 14, 0, 0, 0, DateTimeKind.Utc), 1200m, -2, "Case where the members claim falls outside policy date range.", "Policy expired" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Scenarios_PolicyId",
                table: "Scenarios",
                column: "PolicyId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Scenarios");

            migrationBuilder.DropColumn(
                name: "DeductibleMet",
                table: "Policies");

            migrationBuilder.DropColumn(
                name: "AllowedAmount",
                table: "Claims");

            migrationBuilder.DropColumn(
                name: "BilledAmount",
                table: "Claims");

            migrationBuilder.AlterColumn<double>(
                name: "CoinsuranceRate",
                table: "Policies",
                type: "float",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<double>(
                name: "AnnualOutOfPocketMaximum",
                table: "Policies",
                type: "float",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<double>(
                name: "AnnualDeductible",
                table: "Policies",
                type: "float",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddColumn<double>(
                name: "DeductiblePaid",
                table: "Policies",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.UpdateData(
                table: "Policies",
                keyColumn: "PolicyId",
                keyValue: -2,
                columns: new[] { "AnnualDeductible", "AnnualOutOfPocketMaximum", "CoinsuranceRate", "DeductiblePaid" },
                values: new object[] { 1000.0, 4000.0, 0.10000000000000001, 0.0 });

            migrationBuilder.UpdateData(
                table: "Policies",
                keyColumn: "PolicyId",
                keyValue: -1,
                columns: new[] { "AnnualDeductible", "AnnualOutOfPocketMaximum", "CoinsuranceRate", "DeductiblePaid" },
                values: new object[] { 2250.0, 5000.0, 0.0, 0.0 });
        }
    }
}
