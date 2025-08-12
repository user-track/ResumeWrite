using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ResumeWrite.Client.Migrations
{
    /// <inheritdoc />
    public partial class localdb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "InterviewId",
                table: "Resumes",
                newName: "InterviewPanelId");

            migrationBuilder.CreateTable(
                name: "Company",
                columns: table => new
                {
                    CompanyID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    EmailSmtp = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    EmailUname = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    EmailPasswd = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Created = table.Column<DateTime>(type: "datetime", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Company", x => x.CompanyID);
                });

            migrationBuilder.CreateTable(
                name: "InterviewPanel",
                columns: table => new
                {
                    InterviewPanelID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InterviewDescription = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    InterviewFrom = table.Column<DateTime>(type: "datetime", nullable: true),
                    InterviewTo = table.Column<DateTime>(type: "datetime", nullable: true),
                    ToListEmails = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ToMessage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CompanyID = table.Column<int>(type: "int", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InterviewPanel", x => x.InterviewPanelID);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Company");

            migrationBuilder.DropTable(
                name: "InterviewPanel");

            migrationBuilder.RenameColumn(
                name: "InterviewPanelId",
                table: "Resumes",
                newName: "InterviewId");
        }
    }
}
