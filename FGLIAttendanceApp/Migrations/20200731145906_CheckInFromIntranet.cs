using Microsoft.EntityFrameworkCore.Migrations;

namespace FGLIAttendanceApp.Migrations
{
    public partial class CheckInFromIntranet : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "request_from_mobile_app",
                table: "FGLI_UpsertAttendance",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "request_from_mobile_app",
                table: "FGLI_UpsertAttendance");
        }
    }
}
