using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EDUQuest.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class mat_rel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LessonId",
                table: "CourseMaterials",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CourseMaterials_LessonId",
                table: "CourseMaterials",
                column: "LessonId");

            migrationBuilder.AddForeignKey(
                name: "FK_CourseMaterials_Lessons_LessonId",
                table: "CourseMaterials",
                column: "LessonId",
                principalTable: "Lessons",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CourseMaterials_Lessons_LessonId",
                table: "CourseMaterials");

            migrationBuilder.DropIndex(
                name: "IX_CourseMaterials_LessonId",
                table: "CourseMaterials");

            migrationBuilder.DropColumn(
                name: "LessonId",
                table: "CourseMaterials");
        }
    }
}
