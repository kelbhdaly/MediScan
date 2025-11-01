using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GredProject.DataAccess.Data.AllMigrations
{
    /// <inheritdoc />
    public partial class EditeTablePendibg : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FullName",
                table: "PendingDoctors",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FullName",
                table: "PendingDoctors");
        }
    }
}
