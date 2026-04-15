using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddAuthToUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PasswordHash",
                table: "Users",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Role",
                table: "Users",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: 1,
                column: "PostedAt",
                value: new DateTime(2026, 4, 15, 14, 52, 54, 798, DateTimeKind.Utc).AddTicks(6173));

            migrationBuilder.UpdateData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: 2,
                column: "PostedAt",
                value: new DateTime(2026, 4, 15, 14, 52, 54, 798, DateTimeKind.Utc).AddTicks(6180));

            migrationBuilder.UpdateData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: 3,
                column: "PostedAt",
                value: new DateTime(2026, 4, 15, 14, 52, 54, 798, DateTimeKind.Utc).AddTicks(6183));

            migrationBuilder.UpdateData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: 4,
                column: "PostedAt",
                value: new DateTime(2026, 4, 15, 14, 52, 54, 798, DateTimeKind.Utc).AddTicks(6185));

            migrationBuilder.UpdateData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: 5,
                column: "PostedAt",
                value: new DateTime(2026, 4, 15, 14, 52, 54, 798, DateTimeKind.Utc).AddTicks(6186));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PasswordHash",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "Role",
                table: "Users");

            migrationBuilder.UpdateData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: 1,
                column: "PostedAt",
                value: new DateTime(2026, 4, 10, 4, 42, 39, 451, DateTimeKind.Utc).AddTicks(7133));

            migrationBuilder.UpdateData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: 2,
                column: "PostedAt",
                value: new DateTime(2026, 4, 10, 4, 42, 39, 451, DateTimeKind.Utc).AddTicks(7140));

            migrationBuilder.UpdateData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: 3,
                column: "PostedAt",
                value: new DateTime(2026, 4, 10, 4, 42, 39, 451, DateTimeKind.Utc).AddTicks(7142));

            migrationBuilder.UpdateData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: 4,
                column: "PostedAt",
                value: new DateTime(2026, 4, 10, 4, 42, 39, 451, DateTimeKind.Utc).AddTicks(7144));

            migrationBuilder.UpdateData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: 5,
                column: "PostedAt",
                value: new DateTime(2026, 4, 10, 4, 42, 39, 451, DateTimeKind.Utc).AddTicks(7146));
        }
    }
}
