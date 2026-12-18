using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CinemaProject.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class X1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SubImages",
                table: "Movies",
                type: "nvarchar(max)",
                nullable: true);
            migrationBuilder.AddColumn<int>(
               name: "ActorId",
               table: "Movies",
               nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
           
        }
    }
}
