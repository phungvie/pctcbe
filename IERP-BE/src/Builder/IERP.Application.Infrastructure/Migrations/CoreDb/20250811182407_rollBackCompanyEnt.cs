using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IERP.Application.Infrastructure.Migrations.CoreDb
{
    /// <inheritdoc />
    public partial class rollBackCompanyEnt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Code",
                schema: "cmn",
                table: "Companies",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
