using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CinemaProject.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class addAgetoActor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Age",
                table: "Actors",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Age",
                table: "Actors");
        }
    }
}
