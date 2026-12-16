using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EGStartups_Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ReplaceStartupWebsiteWithBrandSocialLinks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BrandSocialLinks",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StartupId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Platform = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Url = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BrandSocialLinks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BrandSocialLinks_Startups_StartupId",
                        column: x => x.StartupId,
                        principalTable: "Startups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.Sql(
                """
                INSERT INTO [BrandSocialLinks] ([Id], [StartupId], [Platform], [Url])
                SELECT NEWID(), [Id], N'Website', [Website]
                FROM [Startups]
                WHERE [Website] IS NOT NULL AND LTRIM(RTRIM([Website])) <> N'';
                """);

            migrationBuilder.CreateIndex(
                name: "IX_BrandSocialLinks_StartupId",
                table: "BrandSocialLinks",
                column: "StartupId");

            migrationBuilder.DropColumn(
                name: "Website",
                table: "Startups");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BrandSocialLinks");

            migrationBuilder.AddColumn<string>(
                name: "Website",
                table: "Startups",
                type: "nvarchar(2048)",
                maxLength: 2048,
                nullable: true);
        }
    }
}
