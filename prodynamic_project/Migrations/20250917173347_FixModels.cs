using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace prodynamic_project.Migrations
{
    /// <inheritdoc />
    public partial class FixModels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Students_Subjects_SubjectKey",
                table: "Students");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Subjects",
                table: "Subjects");

            migrationBuilder.RenameTable(
                name: "Subjects",
                newName: "mst_subject");

            migrationBuilder.AddPrimaryKey(
                name: "PK_mst_subject",
                table: "mst_subject",
                column: "SubjectKey");

            migrationBuilder.AddForeignKey(
                name: "FK_Students_mst_subject_SubjectKey",
                table: "Students",
                column: "SubjectKey",
                principalTable: "mst_subject",
                principalColumn: "SubjectKey",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Students_mst_subject_SubjectKey",
                table: "Students");

            migrationBuilder.DropPrimaryKey(
                name: "PK_mst_subject",
                table: "mst_subject");

            migrationBuilder.RenameTable(
                name: "mst_subject",
                newName: "Subjects");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Subjects",
                table: "Subjects",
                column: "SubjectKey");

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Subjects_SubjectKey",
                table: "Students",
                column: "SubjectKey",
                principalTable: "Subjects",
                principalColumn: "SubjectKey",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
