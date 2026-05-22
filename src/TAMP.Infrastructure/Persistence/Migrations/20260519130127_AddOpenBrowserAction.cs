using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TAMP.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddOpenBrowserAction : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ActionTypes",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Code", "Description", "Name" },
                values: new object[] { "OPEN_BROWSER", "Open browser and start session", "Open Browser" });

            migrationBuilder.UpdateData(
                table: "ActionTypes",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Code", "Description", "Name" },
                values: new object[] { "NAVIGATE", "Navigate to URL", "Navigate" });

            migrationBuilder.UpdateData(
                table: "ActionTypes",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Code", "Description", "Name" },
                values: new object[] { "CLICK", "Click on element", "Click" });

            migrationBuilder.UpdateData(
                table: "ActionTypes",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Code", "Description", "Name" },
                values: new object[] { "FILL", "Fill input with text", "Fill" });

            migrationBuilder.UpdateData(
                table: "ActionTypes",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Code", "Description", "Name" },
                values: new object[] { "SELECT", "Select option from dropdown", "Select" });

            migrationBuilder.UpdateData(
                table: "ActionTypes",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Code", "Description", "Name" },
                values: new object[] { "CHECK", "Check checkbox", "Check" });

            migrationBuilder.UpdateData(
                table: "ActionTypes",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Code", "Description", "Name" },
                values: new object[] { "UNCHECK", "Uncheck checkbox", "Uncheck" });

            migrationBuilder.UpdateData(
                table: "ActionTypes",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Code", "Description", "Name" },
                values: new object[] { "VERIFY_TEXT", "Verify element contains text", "Verify Text" });

            migrationBuilder.UpdateData(
                table: "ActionTypes",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Code", "Description", "Name" },
                values: new object[] { "VERIFY_VISIBLE", "Verify element is visible", "Verify Visible" });

            migrationBuilder.UpdateData(
                table: "ActionTypes",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Code", "Description", "Name" },
                values: new object[] { "WAIT", "Wait for specified time", "Wait" });

            migrationBuilder.UpdateData(
                table: "ActionTypes",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Code", "Description", "Name" },
                values: new object[] { "UPLOAD_FILE", "Upload file to input", "Upload File" });

            migrationBuilder.UpdateData(
                table: "ActionTypes",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "Code", "Description", "Name" },
                values: new object[] { "SWITCH_FRAME", "Switch to iframe", "Switch Frame" });

            migrationBuilder.InsertData(
                table: "ActionTypes",
                columns: new[] { "Id", "Code", "Description", "Name" },
                values: new object[] { 13, "CUSTOM", "Execute custom C# code", "Custom Script" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ActionTypes",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.UpdateData(
                table: "ActionTypes",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Code", "Description", "Name" },
                values: new object[] { "NAVIGATE", "Navigate to URL", "Navigate" });

            migrationBuilder.UpdateData(
                table: "ActionTypes",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Code", "Description", "Name" },
                values: new object[] { "CLICK", "Click on element", "Click" });

            migrationBuilder.UpdateData(
                table: "ActionTypes",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Code", "Description", "Name" },
                values: new object[] { "FILL", "Fill input with text", "Fill" });

            migrationBuilder.UpdateData(
                table: "ActionTypes",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Code", "Description", "Name" },
                values: new object[] { "SELECT", "Select option from dropdown", "Select" });

            migrationBuilder.UpdateData(
                table: "ActionTypes",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Code", "Description", "Name" },
                values: new object[] { "CHECK", "Check checkbox", "Check" });

            migrationBuilder.UpdateData(
                table: "ActionTypes",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Code", "Description", "Name" },
                values: new object[] { "UNCHECK", "Uncheck checkbox", "Uncheck" });

            migrationBuilder.UpdateData(
                table: "ActionTypes",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Code", "Description", "Name" },
                values: new object[] { "VERIFY_TEXT", "Verify element contains text", "Verify Text" });

            migrationBuilder.UpdateData(
                table: "ActionTypes",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Code", "Description", "Name" },
                values: new object[] { "VERIFY_VISIBLE", "Verify element is visible", "Verify Visible" });

            migrationBuilder.UpdateData(
                table: "ActionTypes",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Code", "Description", "Name" },
                values: new object[] { "WAIT", "Wait for specified time", "Wait" });

            migrationBuilder.UpdateData(
                table: "ActionTypes",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Code", "Description", "Name" },
                values: new object[] { "UPLOAD_FILE", "Upload file to input", "Upload File" });

            migrationBuilder.UpdateData(
                table: "ActionTypes",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Code", "Description", "Name" },
                values: new object[] { "SWITCH_FRAME", "Switch to iframe", "Switch Frame" });

            migrationBuilder.UpdateData(
                table: "ActionTypes",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "Code", "Description", "Name" },
                values: new object[] { "CUSTOM", "Execute custom C# code", "Custom Script" });
        }
    }
}
