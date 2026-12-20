using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EGStartups_Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddProductActiveStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Products");

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Products",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.Sql(
                """
                UPDATE [Products]
                SET [IsActive] = CASE WHEN [Stock] > 0 THEN 1 ELSE 0 END;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Products");

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Products",
                type: "bit",
                nullable: false,
                computedColumnSql: "CASE WHEN [Stock] > 0 THEN CONVERT(bit, 1) ELSE CONVERT(bit, 0) END",
                stored: true);
        }
    }
}
