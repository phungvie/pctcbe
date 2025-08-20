using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IERP.Application.Infrastructure.Migrations.CoreDb
{
    /// <inheritdoc />
    public partial class createSystemTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "System",
                schema: "idt",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_System", x => x.Id);
                });

			migrationBuilder.AddColumn<Guid>(
	           name: "FK_SystemId",
	           schema: "idt",
	           table: "Users",
	           type: "uniqueidentifier",
	           nullable: true);

			// Thêm foreign key từ Users → System
			migrationBuilder.AddForeignKey(
				name: "FK_Users_System_FK_SystemId",
				schema: "idt",
				table: "Users",
				column: "FK_SystemId",
				principalSchema: "idt",
				principalTable: "System",
				principalColumn: "Id"
			);
		}

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "System",
                schema: "idt");
        }
    }
}
