using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace clinicSystem.Migrations
{
    /// <inheritdoc />
    public partial class correctDoctorModel2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_doctors_FullName",
                table: "doctors",
                column: "FullName",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_doctors_FullName",
                table: "doctors");
        }
    }
}
