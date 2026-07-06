using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RoomBooking.API.Migrations
{
    /// <inheritdoc />
    public partial class AddNotificationRelatedBooking : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RelatedBookingRequestId",
                table: "Notifications",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RelatedBookingRequestId",
                table: "Notifications");
        }
    }
}
