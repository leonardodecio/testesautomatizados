using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TAMP.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddTestTypeAndApiActionTypes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TestType",
                table: "TestCases",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "UI");

            migrationBuilder.CreateIndex(
                name: "IX_StepResults_TestStepId",
                table: "StepResults",
                column: "TestStepId");

            migrationBuilder.AddForeignKey(
                name: "FK_StepResults_TestSteps_TestStepId",
                table: "StepResults",
                column: "TestStepId",
                principalTable: "TestSteps",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StepResults_TestSteps_TestStepId",
                table: "StepResults");

            migrationBuilder.DropIndex(
                name: "IX_StepResults_TestStepId",
                table: "StepResults");

            migrationBuilder.DropColumn(
                name: "TestType",
                table: "TestCases");
        }
    }
}
