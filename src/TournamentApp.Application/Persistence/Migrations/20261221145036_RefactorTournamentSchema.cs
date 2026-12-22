using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TournamentApp.Application.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RefactorTournamentSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TournamentParticipants_Participants_ParticipantId",
                table: "TournamentParticipants");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "Tournaments");

            migrationBuilder.DropColumn(
                name: "EndDate",
                table: "Tournaments");

            migrationBuilder.Sql(
                "UPDATE [Tournaments] SET [Name] = FORMAT([StartDate], 'dd.MM.yyyy') WHERE [Name] IS NULL OR LTRIM(RTRIM([Name])) = '';");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Tournaments",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "MatchesPerOpponent",
                table: "Tournaments",
                type: "int",
                nullable: false,
                defaultValue: 1,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<bool>(
                name: "HasThirdPlaceMatch",
                table: "Tournaments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "PlayoffMatchesPerRound",
                table: "Tournaments",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.Sql(
                "UPDATE [TournamentParticipants] SET [TeamName] = LEFT([TeamName], 100) WHERE LEN([TeamName]) > 100;");

            migrationBuilder.AlterColumn<string>(
                name: "TeamName",
                table: "TournamentParticipants",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.Sql(
                "UPDATE [TournamentParticipants] SET [TeamName] = NULL WHERE LTRIM(RTRIM([TeamName])) = '';");

            migrationBuilder.AlterColumn<int>(
                name: "Type",
                table: "Matches",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_TournamentParticipants_Participants_ParticipantId",
                table: "TournamentParticipants",
                column: "ParticipantId",
                principalTable: "Participants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            var legacyProcedures = new[]
            {
                "sp_GetAllTournaments",
                "sp_GetTournamentById",
                "sp_CreateTournament",
                "sp_AddSingleTournamentParticipant",
                "sp_CreateTournamentMatches",
                "sp_UpdateTournament",
                "sp_DeleteTournament",
                "sp_GetTournamentMatches",
                "sp_GetMatchById",
                "sp_UpdateMatchResult",
                "sp_GetAllParticipants",
                "sp_CreateParticipant",
                "sp_GetParticipantById",
                "sp_UpdateParticipant",
                "sp_DeleteParticipant",
                "sp_GetTournamentStandings",
                "sp_GetParticipantStatistics",
                "sp_GetHeadToHeadStatistics",
                "sp_GeneratePlayoff",
                "sp_GenerateFinal",
                "sp_GenerateRandomGroupResults"
            };

            foreach (var procedureName in legacyProcedures)
            {
                migrationBuilder.Sql($"DROP PROCEDURE IF EXISTS [{procedureName}];");
            }

            var legacyViews = new[]
            {
                "vw_TournamentWithParticipants",
                "vw_MatchDetails",
                "vw_TournamentStandings",
                "vw_ParticipantStatistics",
                "vw_HeadToHeadStatistics",
                "vw_PlayoffWinners"
            };

            foreach (var viewName in legacyViews)
            {
                migrationBuilder.Sql($"DROP VIEW IF EXISTS [{viewName}];");
            }
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TournamentParticipants_Participants_ParticipantId",
                table: "TournamentParticipants");

            migrationBuilder.DropColumn(
                name: "HasThirdPlaceMatch",
                table: "Tournaments");

            migrationBuilder.DropColumn(
                name: "PlayoffMatchesPerRound",
                table: "Tournaments");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Tournaments",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<int>(
                name: "MatchesPerOpponent",
                table: "Tournaments",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldDefaultValue: 1);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Tournaments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "EndDate",
                table: "Tournaments",
                type: "datetime2",
                nullable: true);

            migrationBuilder.Sql(
                "UPDATE [TournamentParticipants] SET [TeamName] = N'' WHERE [TeamName] IS NULL;");

            migrationBuilder.AlterColumn<string>(
                name: "TeamName",
                table: "TournamentParticipants",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Type",
                table: "Matches",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldDefaultValue: 0);

            migrationBuilder.AddForeignKey(
                name: "FK_TournamentParticipants_Participants_ParticipantId",
                table: "TournamentParticipants",
                column: "ParticipantId",
                principalTable: "Participants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
