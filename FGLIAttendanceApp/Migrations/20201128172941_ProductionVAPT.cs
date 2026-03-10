using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace FGLIAttendanceApp.Migrations
{
    public partial class ProductionVAPT : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "dob",
                table: "FGLI_Users",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "attendance_checkin_stage",
                table: "FGLI_Users",
                unicode: false,
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "device_id",
                table: "FGLI_Users",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "device_type",
                table: "FGLI_Users",
                unicode: false,
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "generate_otp_attempts",
                table: "FGLI_Users",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "last_otp_generated_at",
                table: "FGLI_Users",
                type: "datetime",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "otp_expiry_date",
                table: "FGLI_Users",
                type: "datetime",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "log_trace_id",
                table: "FGLI_ErroLogs",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "log_trace_id",
                table: "FGLI_Bot_ErroLogs",
                maxLength: 50,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "FGLI_LeaveType",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    leavetype_name = table.Column<string>(unicode: false, maxLength: 200, nullable: true),
                    leavetype_code = table.Column<string>(unicode: false, maxLength: 200, nullable: true),
                    leavetype_shortcode = table.Column<string>(unicode: false, maxLength: 200, nullable: true),
                    leavetype_fullcode = table.Column<string>(unicode: false, maxLength: 200, nullable: true),
                    leavetype_keyword = table.Column<string>(unicode: false, maxLength: 200, nullable: true),
                    leavetype_leavebalancecontent = table.Column<string>(unicode: false, maxLength: 200, nullable: true),
                    leavetype_leaveQnA = table.Column<string>(unicode: false, nullable: true)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "FGLI_UpsertAttendance_Temp",
                columns: table => new
                {
                    id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    userId = table.Column<string>(maxLength: 10, nullable: true),
                    externalCode = table.Column<string>(maxLength: 20, nullable: true),
                    startDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    startTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    endTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    timeType = table.Column<string>(maxLength: 20, nullable: true),
                    cust_Latitude = table.Column<string>(maxLength: 20, nullable: true),
                    cust_LocationID = table.Column<string>(maxLength: 20, nullable: true),
                    cust_Longitude = table.Column<string>(maxLength: 20, nullable: true),
                    cust_SigninIP = table.Column<string>(maxLength: 50, nullable: true),
                    cust_SignoutIP = table.Column<string>(maxLength: 50, nullable: true),
                    synced_With_SF = table.Column<bool>(nullable: true),
                    checked_out_manually = table.Column<bool>(nullable: true),
                    request_from_mobile_app = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FGLI_UpsertAttendance_Temp", x => x.id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FGLI_LeaveType");

            migrationBuilder.DropTable(
                name: "FGLI_UpsertAttendance_Temp");

            migrationBuilder.DropColumn(
                name: "attendance_checkin_stage",
                table: "FGLI_Users");

            migrationBuilder.DropColumn(
                name: "device_id",
                table: "FGLI_Users");

            migrationBuilder.DropColumn(
                name: "device_type",
                table: "FGLI_Users");

            migrationBuilder.DropColumn(
                name: "generate_otp_attempts",
                table: "FGLI_Users");

            migrationBuilder.DropColumn(
                name: "last_otp_generated_at",
                table: "FGLI_Users");

            migrationBuilder.DropColumn(
                name: "otp_expiry_date",
                table: "FGLI_Users");

            migrationBuilder.DropColumn(
                name: "log_trace_id",
                table: "FGLI_ErroLogs");

            migrationBuilder.DropColumn(
                name: "log_trace_id",
                table: "FGLI_Bot_ErroLogs");

            migrationBuilder.AlterColumn<DateTime>(
                name: "dob",
                table: "FGLI_Users",
                type: "datetime",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldNullable: true);
        }
    }
}
