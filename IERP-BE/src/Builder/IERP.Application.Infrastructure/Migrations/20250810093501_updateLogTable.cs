using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IERP.Application.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class updateLogTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "idt",
                table: "Log");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "idt",
                table: "Log");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "idt",
                table: "Log",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedBy",
                schema: "idt",
                table: "Log",
                type: "uniqueidentifier",
                nullable: true);
        }
    }
}
