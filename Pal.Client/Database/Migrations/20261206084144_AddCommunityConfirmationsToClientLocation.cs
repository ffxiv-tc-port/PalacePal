using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pal.Client.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddCommunityConfirmationsToClientLocation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CommunityConfirmations",
                table: "Locations",
                type: "INTEGER",
                nullable: false,
                defaultValue: -1);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CommunityConfirmations",
                table: "Locations");
        }
    }
}
