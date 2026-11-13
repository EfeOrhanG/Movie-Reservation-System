using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using MovieAPI.Data;

#nullable disable

namespace MovieAPI.Data.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261112023000_StandardizeReservationNames")]
public partial class StandardizeReservationNames : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Rezervations_MovieSessions_movie_session_id",
            table: "Rezervations");
        migrationBuilder.DropForeignKey(
            name: "FK_Rezervations_Users_user_id",
            table: "Rezervations");
        migrationBuilder.DropForeignKey(
            name: "FK_Payments_Rezervations_reservation_id",
            table: "Payments");
        migrationBuilder.DropForeignKey(
            name: "FK_rezerv_details_Rezervations_rezervation_id",
            table: "rezerv_details");
        migrationBuilder.DropForeignKey(
            name: "FK_rezerv_details_Seats_seat_id",
            table: "rezerv_details");

        migrationBuilder.RenameIndex(
            name: "IX_Rezervations_movie_session_id",
            table: "Rezervations",
            newName: "IX_Reservations_movie_session_id");
        migrationBuilder.RenameIndex(
            name: "IX_Rezervations_user_id",
            table: "Rezervations",
            newName: "IX_Reservations_user_id");
        migrationBuilder.RenameIndex(
            name: "IX_rezerv_details_rezervation_id_seat_id",
            table: "rezerv_details",
            newName: "IX_reserv_details_reservation_id_seat_id");
        migrationBuilder.RenameIndex(
            name: "IX_rezerv_details_seat_id",
            table: "rezerv_details",
            newName: "IX_reserv_details_seat_id");

        migrationBuilder.RenameTable(
            name: "Rezervations",
            newName: "Reservations");
        migrationBuilder.RenameTable(
            name: "rezerv_details",
            newName: "reserv_details");
        migrationBuilder.RenameColumn(
            name: "rezervation_id",
            table: "reserv_details",
            newName: "reservation_id");

        migrationBuilder.AddForeignKey(
            name: "FK_Reservations_MovieSessions_movie_session_id",
            table: "Reservations",
            column: "movie_session_id",
            principalTable: "MovieSessions",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
        migrationBuilder.AddForeignKey(
            name: "FK_Reservations_Users_user_id",
            table: "Reservations",
            column: "user_id",
            principalTable: "Users",
            principalColumn: "id",
            onDelete: ReferentialAction.Restrict);
        migrationBuilder.AddForeignKey(
            name: "FK_Payments_Reservations_reservation_id",
            table: "Payments",
            column: "reservation_id",
            principalTable: "Reservations",
            principalColumn: "id",
            onDelete: ReferentialAction.Restrict);
        migrationBuilder.AddForeignKey(
            name: "FK_reserv_details_Reservations_reservation_id",
            table: "reserv_details",
            column: "reservation_id",
            principalTable: "Reservations",
            principalColumn: "id",
            onDelete: ReferentialAction.Restrict);
        migrationBuilder.AddForeignKey(
            name: "FK_reserv_details_Seats_seat_id",
            table: "reserv_details",
            column: "seat_id",
            principalTable: "Seats",
            principalColumn: "id",
            onDelete: ReferentialAction.Restrict);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Reservations_MovieSessions_movie_session_id",
            table: "Reservations");
        migrationBuilder.DropForeignKey(
            name: "FK_Reservations_Users_user_id",
            table: "Reservations");
        migrationBuilder.DropForeignKey(
            name: "FK_Payments_Reservations_reservation_id",
            table: "Payments");
        migrationBuilder.DropForeignKey(
            name: "FK_reserv_details_Reservations_reservation_id",
            table: "reserv_details");
        migrationBuilder.DropForeignKey(
            name: "FK_reserv_details_Seats_seat_id",
            table: "reserv_details");

        migrationBuilder.RenameColumn(
            name: "reservation_id",
            table: "reserv_details",
            newName: "rezervation_id");
        migrationBuilder.RenameTable(
            name: "reserv_details",
            newName: "rezerv_details");
        migrationBuilder.RenameTable(
            name: "Reservations",
            newName: "Rezervations");

        migrationBuilder.RenameIndex(
            name: "IX_Reservations_movie_session_id",
            table: "Rezervations",
            newName: "IX_Rezervations_movie_session_id");
        migrationBuilder.RenameIndex(
            name: "IX_Reservations_user_id",
            table: "Rezervations",
            newName: "IX_Rezervations_user_id");
        migrationBuilder.RenameIndex(
            name: "IX_reserv_details_reservation_id_seat_id",
            table: "rezerv_details",
            newName: "IX_rezerv_details_rezervation_id_seat_id");
        migrationBuilder.RenameIndex(
            name: "IX_reserv_details_seat_id",
            table: "rezerv_details",
            newName: "IX_rezerv_details_seat_id");

        migrationBuilder.AddForeignKey(
            name: "FK_Rezervations_MovieSessions_movie_session_id",
            table: "Rezervations",
            column: "movie_session_id",
            principalTable: "MovieSessions",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
        migrationBuilder.AddForeignKey(
            name: "FK_Rezervations_Users_user_id",
            table: "Rezervations",
            column: "user_id",
            principalTable: "Users",
            principalColumn: "id",
            onDelete: ReferentialAction.Restrict);
        migrationBuilder.AddForeignKey(
            name: "FK_Payments_Rezervations_reservation_id",
            table: "Payments",
            column: "reservation_id",
            principalTable: "Rezervations",
            principalColumn: "id",
            onDelete: ReferentialAction.Restrict);
        migrationBuilder.AddForeignKey(
            name: "FK_rezerv_details_Rezervations_rezervation_id",
            table: "rezerv_details",
            column: "rezervation_id",
            principalTable: "Rezervations",
            principalColumn: "id",
            onDelete: ReferentialAction.Restrict);
        migrationBuilder.AddForeignKey(
            name: "FK_rezerv_details_Seats_seat_id",
            table: "rezerv_details",
            column: "seat_id",
            principalTable: "Seats",
            principalColumn: "id",
            onDelete: ReferentialAction.Restrict);
    }
}
