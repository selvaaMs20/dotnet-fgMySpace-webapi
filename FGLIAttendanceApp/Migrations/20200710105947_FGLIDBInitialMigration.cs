using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace FGLIAttendanceApp.Migrations
{
    public partial class FGLIDBInitialMigration : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "App_ErrorLog",
                columns: table => new
                {
                    error_id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    error = table.Column<string>(nullable: true),
                    stackTrace = table.Column<string>(nullable: true),
                    deviceParameters = table.Column<string>(nullable: true),
                    applicationParameters = table.Column<string>(nullable: true),
                    customParameters = table.Column<string>(nullable: true),
                    dateTime = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_App_ErrorLog", x => x.error_id);
                });

            migrationBuilder.CreateTable(
                name: "FGLI_Bot_ErroLogs",
                columns: table => new
                {
                    id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    log_time = table.Column<DateTime>(type: "datetime", nullable: true),
                    error_message = table.Column<string>(maxLength: 2000, nullable: true),
                    stack_trace = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FGLI_Bot_ErroLogs", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "FGLI_ErroLogs",
                columns: table => new
                {
                    id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    log_time = table.Column<DateTime>(type: "datetime", nullable: true),
                    error_message = table.Column<string>(maxLength: 2000, nullable: true),
                    stack_trace = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FGLI_ErroLogs", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "FGLI_Locations",
                columns: table => new
                {
                    externalCode = table.Column<string>(maxLength: 30, nullable: false),
                    id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    cust_Latitude = table.Column<string>(maxLength: 50, nullable: true),
                    cust_Longitude = table.Column<string>(maxLength: 50, nullable: true),
                    createdBy = table.Column<string>(maxLength: 30, nullable: true),
                    cust_RadiustoCover = table.Column<string>(unicode: false, maxLength: 50, nullable: true),
                    lastModifiedDateTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    externalName = table.Column<string>(maxLength: 30, nullable: true),
                    lastModifiedBy = table.Column<string>(maxLength: 30, nullable: true),
                    effectiveStartDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    createdDateTime = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FGLI_Locations", x => x.externalCode);
                });

            migrationBuilder.CreateTable(
                name: "FGLI_SFAPILogs",
                columns: table => new
                {
                    id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    request_time = table.Column<DateTime>(type: "datetime", nullable: true),
                    status_code = table.Column<string>(maxLength: 10, nullable: true),
                    method = table.Column<string>(maxLength: 10, nullable: true),
                    request_uri = table.Column<string>(maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FGLI_SFAPILogs", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "FGLI_UpsertAttendance",
                columns: table => new
                {
                    id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    userId = table.Column<string>(maxLength: 10, nullable: true),
                    externalCode = table.Column<string>(maxLength: 20, nullable: true),
                    startDate = table.Column<DateTime>(type: "date", nullable: true),
                    startTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    endTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    timeType = table.Column<string>(maxLength: 20, nullable: true),
                    cust_Latitude = table.Column<string>(maxLength: 20, nullable: true),
                    cust_LocationID = table.Column<string>(unicode: false, maxLength: 20, nullable: true),
                    cust_Longitude = table.Column<string>(unicode: false, maxLength: 20, nullable: true),
                    cust_SigninIP = table.Column<string>(maxLength: 50, nullable: true),
                    cust_SignoutIP = table.Column<string>(maxLength: 50, nullable: true),
                    synced_With_SF = table.Column<bool>(nullable: true),
                    checked_out_manually = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FGLI_UpsertAttendance", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "FGLI_UserDevice",
                columns: table => new
                {
                    id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    user_id = table.Column<string>(maxLength: 10, nullable: false),
                    device_id = table.Column<string>(maxLength: 20, nullable: true),
                    api_key = table.Column<string>(maxLength: 20, nullable: true),
                    device_type = table.Column<string>(maxLength: 20, nullable: true),
                    device_model = table.Column<string>(unicode: false, maxLength: 20, nullable: true),
                    fcm_token = table.Column<string>(maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FGLI_UserDevice", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "FGLI_Users",
                columns: table => new
                {
                    user_id = table.Column<string>(maxLength: 10, nullable: false),
                    id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    user_name = table.Column<string>(unicode: false, maxLength: 50, nullable: true),
                    mobile_number = table.Column<string>(maxLength: 20, nullable: true),
                    business_email = table.Column<string>(unicode: false, maxLength: 100, nullable: true),
                    dob = table.Column<DateTime>(type: "datetime", nullable: true),
                    wfh = table.Column<string>(maxLength: 20, nullable: true),
                    roaming = table.Column<string>(maxLength: 20, nullable: true),
                    location = table.Column<string>(maxLength: 20, nullable: true),
                    user_status = table.Column<string>(unicode: false, maxLength: 20, nullable: true),
                    access_code = table.Column<string>(unicode: false, maxLength: 20, nullable: true),
                    is_firstTime = table.Column<string>(unicode: false, maxLength: 5, nullable: true),
                    person_id = table.Column<string>(unicode: false, maxLength: 50, nullable: true),
                    employment_start_date = table.Column<DateTime>(type: "datetime", nullable: true),
                    employment_end_date = table.Column<DateTime>(type: "datetime", nullable: true),
                    record_created_date = table.Column<DateTime>(type: "datetime", nullable: true),
                    record_last_modified_date = table.Column<DateTime>(type: "datetime", nullable: true),
                    first_photo_loc_lat = table.Column<string>(maxLength: 50, nullable: true),
                    first_photo_loc_long = table.Column<string>(maxLength: 50, nullable: true),
                    photo_id_for_sf_image = table.Column<int>(nullable: true),
                    cognitive_error_for_sf_image = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__FGLI_Use__B9BE370F3430554F", x => x.user_id);
                });

            migrationBuilder.CreateTable(
                name: "FGLI_UserPhotos",
                columns: table => new
                {
                    id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    user_id = table.Column<string>(maxLength: 10, nullable: false),
                    imageUrl = table.Column<string>(nullable: true),
                    persistentFaceId = table.Column<string>(unicode: false, maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FGLI_UserPhotos", x => x.id);
                    table.ForeignKey(
                        name: "FK_FGLI_UserPhotos_FGLI_Users",
                        column: x => x.user_id,
                        principalTable: "FGLI_Users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FGLI_UserPhotos_user_id",
                table: "FGLI_UserPhotos",
                column: "user_id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "App_ErrorLog");

            migrationBuilder.DropTable(
                name: "FGLI_Bot_ErroLogs");

            migrationBuilder.DropTable(
                name: "FGLI_ErroLogs");

            migrationBuilder.DropTable(
                name: "FGLI_Locations");

            migrationBuilder.DropTable(
                name: "FGLI_SFAPILogs");

            migrationBuilder.DropTable(
                name: "FGLI_UpsertAttendance");

            migrationBuilder.DropTable(
                name: "FGLI_UserDevice");

            migrationBuilder.DropTable(
                name: "FGLI_UserPhotos");

            migrationBuilder.DropTable(
                name: "FGLI_Users");
        }
    }
}
