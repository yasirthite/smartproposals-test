using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace smart_proposals_api.Migrations
{
    /// <inheritdoc />
    public partial class UpdateAdminPasswordHash : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444444"),
                column: "PasswordHash",
                value: "$2a$11$9fq4Mlq6zrEIziz1D5rwxeilxKlcCod3pQVOBokDgIZL08OLU8Ccm");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444444"),
                column: "PasswordHash",
                value: "$2a$11$3p024yUu0aSPg2v52i2i.O8hY2i.rLd3.tX.uV.wS.sY.z.a.b.c");
        }
    }
}
