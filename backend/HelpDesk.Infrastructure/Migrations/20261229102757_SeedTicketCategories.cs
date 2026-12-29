using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HelpDesk.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedTicketCategories : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "TicketCategories",
                columns: new[] { "Id", "CreatedAt", "Description", "Name" },
                values: new object[,]
                {
                    { new Guid("1944de46-e965-4b52-9715-2ddffe77dc1a"), new DateTime(2026, 12, 29, 10, 0, 0, 0, DateTimeKind.Utc), "Payment and billing concerns", "Billing" },
                    { new Guid("512f2b9c-c16d-4cd1-a409-0ec5f6a6c7dd"), new DateTime(2026, 12, 29, 10, 0, 0, 0, DateTimeKind.Utc), "Account access and authentication", "Account Issues" },
                    { new Guid("5af153c2-06ab-4911-8dbc-d7c8c6e75c75"), new DateTime(2026, 12, 29, 10, 0, 0, 0, DateTimeKind.Utc), "General questions and requests", "General Inquiry" },
                    { new Guid("f3a59c6a-2fa9-47f0-bf13-71d13f02176a"), new DateTime(2026, 12, 29, 10, 0, 0, 0, DateTimeKind.Utc), "Technical issues and troubleshooting", "Technical Support" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "TicketCategories",
                keyColumn: "Id",
                keyValue: new Guid("1944de46-e965-4b52-9715-2ddffe77dc1a"));

            migrationBuilder.DeleteData(
                table: "TicketCategories",
                keyColumn: "Id",
                keyValue: new Guid("512f2b9c-c16d-4cd1-a409-0ec5f6a6c7dd"));

            migrationBuilder.DeleteData(
                table: "TicketCategories",
                keyColumn: "Id",
                keyValue: new Guid("5af153c2-06ab-4911-8dbc-d7c8c6e75c75"));

            migrationBuilder.DeleteData(
                table: "TicketCategories",
                keyColumn: "Id",
                keyValue: new Guid("f3a59c6a-2fa9-47f0-bf13-71d13f02176a"));
        }
    }
}
