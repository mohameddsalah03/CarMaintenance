using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarMaintenance.Infrastructure.Persistence.Data.Migrations
{
    /// <inheritdoc />
    public partial class RemoveTechIdFromBookingService : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BookingServices_Technicians_TechnicianId",
                table: "BookingServices");

            migrationBuilder.DropIndex(
                name: "IX_BookingServices_TechnicianId",
                table: "BookingServices");

            migrationBuilder.DropColumn(
                name: "TechnicianId",
                table: "BookingServices");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TechnicianId",
                table: "BookingServices",
                type: "nvarchar(500)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_BookingServices_TechnicianId",
                table: "BookingServices",
                column: "TechnicianId");

            migrationBuilder.AddForeignKey(
                name: "FK_BookingServices_Technicians_TechnicianId",
                table: "BookingServices",
                column: "TechnicianId",
                principalTable: "Technicians",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }
    }
}
