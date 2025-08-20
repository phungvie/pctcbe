using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IERP.Application.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class MdTitleandUserInfo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "cmn");

            migrationBuilder.AddColumn<Guid>(
                name: "FK_MdTitleId",
                schema: "idt",
                table: "Users",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "FK_UserInfoId",
                schema: "idt",
                table: "Users",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "MdTitle",
                schema: "cmn",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MdTitle", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserInfo",
                schema: "idt",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Birthday = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Age = table.Column<byte>(type: "tinyint", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserInfo", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Users_FK_MdTitleId",
                schema: "idt",
                table: "Users",
                column: "FK_MdTitleId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_FK_UserInfoId",
                schema: "idt",
                table: "Users",
                column: "FK_UserInfoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_MdTitle_FK_MdTitleId",
                schema: "idt",
                table: "Users",
                column: "FK_MdTitleId",
                principalSchema: "cmn",
                principalTable: "MdTitle",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_UserInfo_FK_UserInfoId",
                schema: "idt",
                table: "Users",
                column: "FK_UserInfoId",
                principalSchema: "idt",
                principalTable: "UserInfo",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Users_MdTitle_FK_MdTitleId",
                schema: "idt",
                table: "Users");

            migrationBuilder.DropForeignKey(
                name: "FK_Users_UserInfo_FK_UserInfoId",
                schema: "idt",
                table: "Users");

            migrationBuilder.DropTable(
                name: "MdTitle",
                schema: "cmn");

            migrationBuilder.DropTable(
                name: "UserInfo",
                schema: "idt");

            migrationBuilder.DropIndex(
                name: "IX_Users_FK_MdTitleId",
                schema: "idt",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_FK_UserInfoId",
                schema: "idt",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "FK_MdTitleId",
                schema: "idt",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "FK_UserInfoId",
                schema: "idt",
                table: "Users");
        }
    }
}
