using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TAMP.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddSystemsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TestScenarioExecutions_TestScenarios_TestScenarioId1",
                table: "TestScenarioExecutions");

            migrationBuilder.DropIndex(
                name: "IX_TestScenarioExecutions_TestScenarioId1",
                table: "TestScenarioExecutions");

            migrationBuilder.DropColumn(
                name: "TestScenarioId1",
                table: "TestScenarioExecutions");

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedAt",
                table: "TestScenarios",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<int>(
                name: "Status",
                table: "TestScenarioExecutions",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.CreateTable(
                name: "Systems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    BaseUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    Environment = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Systems", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Systems_IsActive",
                table: "Systems",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_Systems_Name",
                table: "Systems",
                column: "Name");

            migrationBuilder.AddForeignKey(
                name: "FK_PageObjects_Systems_SystemId",
                table: "PageObjects",
                column: "SystemId",
                principalTable: "Systems",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TestCases_Systems_SystemId",
                table: "TestCases",
                column: "SystemId",
                principalTable: "Systems",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PageObjects_Systems_SystemId",
                table: "PageObjects");

            migrationBuilder.DropForeignKey(
                name: "FK_TestCases_Systems_SystemId",
                table: "TestCases");

            migrationBuilder.DropTable(
                name: "Systems");

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedAt",
                table: "TestScenarios",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "TestScenarioExecutions",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "TestScenarioId1",
                table: "TestScenarioExecutions",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TestScenarioExecutions_TestScenarioId1",
                table: "TestScenarioExecutions",
                column: "TestScenarioId1");

            migrationBuilder.AddForeignKey(
                name: "FK_TestScenarioExecutions_TestScenarios_TestScenarioId1",
                table: "TestScenarioExecutions",
                column: "TestScenarioId1",
                principalTable: "TestScenarios",
                principalColumn: "Id");
        }
    }
}
