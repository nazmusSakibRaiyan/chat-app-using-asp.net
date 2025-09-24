using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ChatCollaborationApi.Migrations
{
    /// <inheritdoc />
    public partial class RemoveSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Bio", "CreatedAt", "Email", "FirstName", "IsActive", "LastLoginAt", "LastName", "PasswordHash", "ProfilePictureUrl", "Role", "UpdatedAt", "Username" },
                values: new object[] { 1, null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "admin@chatcollaboration.com", "System", true, null, "Administrator", "$2a$11$hHQ2ZYosgj2YdEt/YmcjROmyyqgxUxP0Kad5pvfMQ15zWwRHJEF7S", null, 2, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "admin" });
        }
    }
}
