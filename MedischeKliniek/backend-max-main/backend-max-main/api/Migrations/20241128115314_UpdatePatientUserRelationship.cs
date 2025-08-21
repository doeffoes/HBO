using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace api.Migrations
{
    /// <inheritdoc />
    public partial class UpdatePatientUserRelationship : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PatientBSN",
                table: "user",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_user_PatientBSN",
                table: "user",
                column: "PatientBSN");

            migrationBuilder.AddForeignKey(
                name: "FK_user_patient_PatientBSN",
                table: "user",
                column: "PatientBSN",
                principalTable: "patient",
                principalColumn: "BSN");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_user_patient_PatientBSN",
                table: "user");

            migrationBuilder.DropIndex(
                name: "IX_user_PatientBSN",
                table: "user");

            migrationBuilder.DropColumn(
                name: "PatientBSN",
                table: "user");
        }
    }
}
