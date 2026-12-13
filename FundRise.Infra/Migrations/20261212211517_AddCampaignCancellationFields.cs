using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FundRise.Infra.Migrations
{
    /// <inheritdoc />
    public partial class AddCampaignCancellationFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CancellationReason",
                table: "Campaigns",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CancelledAt",
                table: "Campaigns",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CancelledByAdminId",
                table: "Campaigns",
                type: "integer",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CancellationReason",
                table: "Campaigns");

            migrationBuilder.DropColumn(
                name: "CancelledAt",
                table: "Campaigns");

            migrationBuilder.DropColumn(
                name: "CancelledByAdminId",
                table: "Campaigns");
        }
    }
}
