using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace clinicSystem.Migrations
{
    /// <inheritdoc />
    public partial class DoctorClinicRelationShip : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "clinicId",
                table: "doctors",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_doctors_clinicId",
                table: "doctors",
                column: "clinicId");

            migrationBuilder.AddForeignKey(
                name: "FK_doctors_clinics_clinicId",
                table: "doctors",
                column: "clinicId",
                principalTable: "clinics",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_doctors_clinics_clinicId",
                table: "doctors");

            migrationBuilder.DropIndex(
                name: "IX_doctors_clinicId",
                table: "doctors");

            migrationBuilder.DropColumn(
                name: "clinicId",
                table: "doctors");
        }
    }
}
