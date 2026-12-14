using System;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TournamentApp.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Participants",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Participants", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Tournaments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Gender = table.Column<int>(type: "int", nullable: false),
                    MatchesPerOpponent = table.Column<int>(type: "int", nullable: false),
                    IsCompleted = table.Column<bool>(type: "bit", nullable: false),
                    PlayoffGenerated = table.Column<bool>(type: "bit", nullable: false),
                    WinnerId = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tournaments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Tournaments_Participants_WinnerId",
                        column: x => x.WinnerId,
                        principalTable: "Participants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Matches",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TournamentId = table.Column<int>(type: "int", nullable: false),
                    HomeParticipantId = table.Column<int>(type: "int", nullable: false),
                    AwayParticipantId = table.Column<int>(type: "int", nullable: false),
                    HomeScore = table.Column<int>(type: "int", nullable: true),
                    AwayScore = table.Column<int>(type: "int", nullable: true),
                    PlayedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsCompleted = table.Column<bool>(type: "bit", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Matches", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Matches_Participants_AwayParticipantId",
                        column: x => x.AwayParticipantId,
                        principalTable: "Participants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Matches_Participants_HomeParticipantId",
                        column: x => x.HomeParticipantId,
                        principalTable: "Participants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Matches_Tournaments_TournamentId",
                        column: x => x.TournamentId,
                        principalTable: "Tournaments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TournamentParticipants",
                columns: table => new
                {
                    TournamentId = table.Column<int>(type: "int", nullable: false),
                    ParticipantId = table.Column<int>(type: "int", nullable: false),
                    JoinedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TeamName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TournamentParticipants", x => new { x.TournamentId, x.ParticipantId });
                    table.ForeignKey(
                        name: "FK_TournamentParticipants_Participants_ParticipantId",
                        column: x => x.ParticipantId,
                        principalTable: "Participants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TournamentParticipants_Tournaments_TournamentId",
                        column: x => x.TournamentId,
                        principalTable: "Tournaments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Matches_AwayParticipantId",
                table: "Matches",
                column: "AwayParticipantId");

            migrationBuilder.CreateIndex(
                name: "IX_Matches_HomeParticipantId",
                table: "Matches",
                column: "HomeParticipantId");

            migrationBuilder.CreateIndex(
                name: "IX_Matches_TournamentId",
                table: "Matches",
                column: "TournamentId");

            migrationBuilder.CreateIndex(
                name: "IX_TournamentParticipants_ParticipantId",
                table: "TournamentParticipants",
                column: "ParticipantId");

            migrationBuilder.CreateIndex(
                name: "IX_Tournaments_WinnerId",
                table: "Tournaments",
                column: "WinnerId");

            ExecuteSqlScript(migrationBuilder, "Views.sql");
            ExecuteSqlScript(migrationBuilder, "StoredProcedures.sql");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            var procedureNames = new[]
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

            foreach (var procedureName in procedureNames)
            {
                migrationBuilder.Sql($"DROP PROCEDURE IF EXISTS {procedureName};");
            }

            var viewNames = new[]
            {
                "vw_TournamentWithParticipants",
                "vw_MatchDetails",
                "vw_TournamentStandings",
                "vw_ParticipantStatistics",
                "vw_HeadToHeadStatistics",
                "vw_PlayoffWinners"
            };

            foreach (var viewName in viewNames)
            {
                migrationBuilder.Sql($"DROP VIEW IF EXISTS {viewName};");
            }

            migrationBuilder.DropTable(
                name: "Matches");

            migrationBuilder.DropTable(
                name: "TournamentParticipants");

            migrationBuilder.DropTable(
                name: "Tournaments");

            migrationBuilder.DropTable(
                name: "Participants");
        }

        private static void ExecuteSqlScript(MigrationBuilder migrationBuilder, string fileName)
        {
            var scriptPath = Path.Combine(Directory.GetCurrentDirectory(), "Scripts", fileName);
            if (!File.Exists(scriptPath))
            {
                scriptPath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Scripts", fileName));
            }

            if (!File.Exists(scriptPath))
            {
                throw new FileNotFoundException($"SQL script not found: {fileName}", scriptPath);
            }

            var sqlScript = File.ReadAllText(scriptPath).Replace("\r\n", "\n");
            var batches = Regex.Split(sqlScript, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase);

            foreach (var batch in batches)
            {
                if (!string.IsNullOrWhiteSpace(batch))
                {
                    migrationBuilder.Sql(batch.Trim());
                }
            }
        }
    }
}
