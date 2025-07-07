using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EDUQuest.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class img2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ImageUrl",
                table: "Courses",
                newName: "ImageName");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ImageName",
                table: "Courses",
                newName: "ImageUrl");
        }
    }
}
