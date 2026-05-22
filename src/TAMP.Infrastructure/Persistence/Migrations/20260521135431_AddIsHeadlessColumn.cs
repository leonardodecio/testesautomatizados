using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TAMP.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddIsHeadlessColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsHeadless",
                table: "TestCases",
                type: "bit",
                nullable: false,
                defaultValue: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsHeadless",
                table: "TestCases");
        }
    }
}
