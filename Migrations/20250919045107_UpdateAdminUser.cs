using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace smart_proposals_api.Migrations
{
    /// <inheritdoc />
    public partial class UpdateAdminUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"));

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "Email", "IsActive", "Name", "PasswordHash", "PasswordResetToken", "ResetTokenExpires", "RoleId" },
                values: new object[] { new Guid("44444444-4444-4444-4444-444444444444"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "admin@webengineers.co.in", true, "WebEngineers Admin", "$2a$11$3p024yUu0aSPg2v52i2i.O8hY2i.rLd3.tX.uV.wS.sY.z.a.b.c", null, null, new Guid("11111111-1111-1111-1111-111111111111") });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444444"));

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "Email", "IsActive", "Name", "PasswordHash", "PasswordResetToken", "ResetTokenExpires", "RoleId" },
                values: new object[] { new Guid("33333333-3333-3333-3333-333333333333"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "yasir.thite@gmail.com", true, "Yasir Thite", "$2a$11$K/VuXj.4JvbS4QyMxzqOZOZl.Y7k4wRH6QZ0V3mXjHqpL8xYT9YNm", null, null, new Guid("11111111-1111-1111-1111-111111111111") });
        }
    }
}
