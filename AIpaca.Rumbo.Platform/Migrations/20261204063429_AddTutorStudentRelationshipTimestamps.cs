using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AIpaca.Rumbo.Platform.Migrations
{
    /// <inheritdoc />
    public partial class AddTutorStudentRelationshipTimestamps : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "authorized_at",
                table: "tutor_student_relationships",
                type: "datetime",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "revoked_at",
                table: "tutor_student_relationships",
                type: "datetime",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "authorized_at",
                table: "tutor_student_relationships");

            migrationBuilder.DropColumn(
                name: "revoked_at",
                table: "tutor_student_relationships");
        }
    }
}
