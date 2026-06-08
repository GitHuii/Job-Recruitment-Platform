using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JobRecruitment.API.Migrations
{
    /// <inheritdoc />
    public partial class UpdateJobStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "Job",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000001"),
                column: "PasswordHash",
                value: "$2a$11$lAHJ6/eCHz3/eO2WElMI8uJ5RYrj3P8EUD3UsKDaOg9au2NXirG0e");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                table: "Job");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000001"),
                column: "PasswordHash",
                value: "$2a$11$Qomq/tP0yXOejUVtP1B6N.Yc576jFnr9Zgt7h9hTOyrq00bTVeuGG");
        }
    }
}
