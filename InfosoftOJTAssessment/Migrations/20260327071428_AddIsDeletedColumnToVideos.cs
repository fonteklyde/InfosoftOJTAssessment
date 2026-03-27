using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InfosoftOJTAssessment.Migrations
{
    /// <inheritdoc />
    public partial class AddIsDeletedColumnToVideos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Videos",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Videos");
        }
    }
}
