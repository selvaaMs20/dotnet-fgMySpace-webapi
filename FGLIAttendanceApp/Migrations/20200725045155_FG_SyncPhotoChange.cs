using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace FGLIAttendanceApp.Migrations
{
    public partial class FG_SyncPhotoChange : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FGLI_UserPhotos_FGLI_Users",
                table: "FGLI_UserPhotos");

            migrationBuilder.DropIndex(
                name: "IX_FGLI_UserPhotos_user_id",
                table: "FGLI_UserPhotos");

            migrationBuilder.AddColumn<DateTime>(
                name: "created_date",
                table: "FGLI_UserPhotos",
                type: "datetime",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "modified_date",
                table: "FGLI_UserPhotos",
                type: "datetime",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "synced_with_sf",
                table: "FGLI_UserPhotos",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "created_date",
                table: "FGLI_UserPhotos");

            migrationBuilder.DropColumn(
                name: "modified_date",
                table: "FGLI_UserPhotos");

            migrationBuilder.DropColumn(
                name: "synced_with_sf",
                table: "FGLI_UserPhotos");

            migrationBuilder.CreateIndex(
                name: "IX_FGLI_UserPhotos_user_id",
                table: "FGLI_UserPhotos",
                column: "user_id");

            migrationBuilder.AddForeignKey(
                name: "FK_FGLI_UserPhotos_FGLI_Users",
                table: "FGLI_UserPhotos",
                column: "user_id",
                principalTable: "FGLI_Users",
                principalColumn: "user_id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
