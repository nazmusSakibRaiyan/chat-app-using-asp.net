using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ChatCollaborationApi.Migrations
{
    /// <inheritdoc />
    public partial class FixSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "PasswordHash", "UpdatedAt" },
                values: new object[] { new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "$2a$11$hHQ2ZYosgj2YdEt/YmcjROmyyqgxUxP0Kad5pvfMQ15zWwRHJEF7S", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "PasswordHash", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 9, 20, 22, 13, 51, 323, DateTimeKind.Utc).AddTicks(2982), "$2a$11$EEK68V9epir1k7bJ6lTQounICQTfcZ/JjCZQYszvIz96kmbv5/ncS", new DateTime(2025, 9, 20, 22, 13, 51, 323, DateTimeKind.Utc).AddTicks(3116) });
        }
    }
}
