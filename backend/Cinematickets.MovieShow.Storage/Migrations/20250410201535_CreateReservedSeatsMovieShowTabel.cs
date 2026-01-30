using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cinematickets.MovieShow.Storage.Migrations
{
    /// <inheritdoc />
    public partial class CreateReservedSeatsMovieShowTabel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ReservedSeatsMovieShows",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MovieShowId = table.Column<int>(type: "int", nullable: false),
                    SeatId = table.Column<int>(type: "int", nullable: false),
                    ReservationQuoteId = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReservedSeatsMovieShows", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReservedSeatsMovieShows_MovieShows_MovieShowId",
                        column: x => x.MovieShowId,
                        principalTable: "MovieShows",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ReservedSeatsMovieShows_Seats_SeatId",
                        column: x => x.SeatId,
                        principalTable: "Seats",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ReservedSeatsMovieShows_MovieShowId",
                table: "ReservedSeatsMovieShows",
                column: "MovieShowId");

            migrationBuilder.CreateIndex(
                name: "IX_ReservedSeatsMovieShows_SeatId",
                table: "ReservedSeatsMovieShows",
                column: "SeatId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ReservedSeatsMovieShows");
        }
    }
}
