using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TAMP.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddTestScenariosOnly : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TestScenarios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    SystemId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestScenarios", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TestScenarioExecutions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TestScenarioId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    StartedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CompletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ErrorMessage = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    ExecutedTestCaseIds = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TestScenarioId1 = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestScenarioExecutions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TestScenarioExecutions_TestScenarios_TestScenarioId",
                        column: x => x.TestScenarioId,
                        principalTable: "TestScenarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TestScenarioExecutions_TestScenarios_TestScenarioId1",
                        column: x => x.TestScenarioId1,
                        principalTable: "TestScenarios",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "TestScenarioTestCases",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TestScenarioId = table.Column<int>(type: "int", nullable: false),
                    TestCaseId = table.Column<int>(type: "int", nullable: false),
                    ExecutionOrder = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestScenarioTestCases", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TestScenarioTestCases_TestCases_TestCaseId",
                        column: x => x.TestCaseId,
                        principalTable: "TestCases",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TestScenarioTestCases_TestScenarios_TestScenarioId",
                        column: x => x.TestScenarioId,
                        principalTable: "TestScenarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TestScenarioExecutions_StartedAt",
                table: "TestScenarioExecutions",
                column: "StartedAt");

            migrationBuilder.CreateIndex(
                name: "IX_TestScenarioExecutions_Status",
                table: "TestScenarioExecutions",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_TestScenarioExecutions_TestScenarioId",
                table: "TestScenarioExecutions",
                column: "TestScenarioId");

            migrationBuilder.CreateIndex(
                name: "IX_TestScenarioExecutions_TestScenarioId1",
                table: "TestScenarioExecutions",
                column: "TestScenarioId1");

            migrationBuilder.CreateIndex(
                name: "IX_TestScenarios_CreatedAt",
                table: "TestScenarios",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_TestScenarios_IsActive",
                table: "TestScenarios",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_TestScenarios_SystemId",
                table: "TestScenarios",
                column: "SystemId");

            migrationBuilder.CreateIndex(
                name: "IX_TestScenarioTestCases_ExecutionOrder",
                table: "TestScenarioTestCases",
                column: "ExecutionOrder");

            migrationBuilder.CreateIndex(
                name: "IX_TestScenarioTestCases_TestCaseId",
                table: "TestScenarioTestCases",
                column: "TestCaseId");

            migrationBuilder.CreateIndex(
                name: "IX_TestScenarioTestCases_TestScenarioId_TestCaseId",
                table: "TestScenarioTestCases",
                columns: new[] { "TestScenarioId", "TestCaseId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TestScenarioExecutions");

            migrationBuilder.DropTable(
                name: "TestScenarioTestCases");

            migrationBuilder.DropTable(
                name: "TestScenarios");
        }
    }
}
