using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Team.Api.Migrations
{
    /// <inheritdoc />
    public partial class ReplaceCrestUrlWithCrestImage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CrestUrl",
                table: "Teams");

            migrationBuilder.AddColumn<byte[]>(
                name: "CrestImage",
                table: "Teams",
                type: "varbinary(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CrestImage",
                table: "Teams");

            migrationBuilder.AddColumn<string>(
                name: "CrestUrl",
                table: "Teams",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
