using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EDUQuest.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class profImg : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ProfileImageName",
                table: "Users",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProfileImageName",
                table: "Users");
        }
    }
}
