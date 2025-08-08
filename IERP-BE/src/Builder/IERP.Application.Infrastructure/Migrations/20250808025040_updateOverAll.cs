using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IERP.Application.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class updateOverAll : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            
            migrationBuilder.CreateIndex(
                name: "IX_Users_FK_SystemId",
                schema: "idt",
                table: "Users",
                column: "FK_SystemId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Users_System_FK_SystemId",
                schema: "idt",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_FK_SystemId",
                schema: "idt",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "FK_SystemId",
                schema: "idt",
                table: "Users");
        }
    }
}
