using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;
using TournamentApp.Interfaces;
using TournamentApp.Models;

namespace TournamentApp.Services;

public class MatchService(IConfiguration configuration) : IMatchService
{
    private readonly string _connectionString = configuration.GetConnectionString("DefaultConnection") ??
                           throw new ArgumentException("Connection string not found");

    public async Task<List<Match>> GetTournamentMatchesAsync(int tournamentId)
    {
        var matches = new List<Match>();

        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        using var command = new SqlCommand("sp_GetTournamentMatches", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.AddWithValue("@TournamentId", tournamentId);

        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            var homeParticipant = new Participant
            {
                Id = reader.GetInt32("HomeParticipantId"),
                Name = reader.GetString("HomeParticipantName")
            };
            var awayParticipant = new Participant
            {
                Id = reader.GetInt32("AwayParticipantId"),
                Name = reader.GetString("AwayParticipantName")
            };

            var match = new Match
            {
                Id = reader.GetInt32("Id"),
                TournamentId = reader.GetInt32("TournamentId"),
                HomeParticipantId = reader.GetInt32("HomeParticipantId"),
                AwayParticipantId = reader.GetInt32("AwayParticipantId"),
                HomeScore = reader.IsDBNull("HomeScore") ? null : reader.GetInt32("HomeScore"),
                AwayScore = reader.IsDBNull("AwayScore") ? null : reader.GetInt32("AwayScore"),
                PlayedAt = reader.IsDBNull("PlayedAt") ? null : reader.GetDateTime("PlayedAt"),
                IsCompleted = reader.GetBoolean("IsCompleted"),
                Type = (TournamentApp.Models.MatchType)reader.GetInt32("Type"),
                CreatedAt = reader.GetDateTime("CreatedAt"),
                HomeParticipant = homeParticipant,
                AwayParticipant = awayParticipant
            };

            matches.Add(match);
        }

        return matches;
    }

    public async Task<Match?> GetMatchByIdAsync(int matchId)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        using var command = new SqlCommand("sp_GetMatchById", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.AddWithValue("@MatchId", matchId);

        using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            var homeParticipant = new Participant
            {
                Id = reader.GetInt32("HomeParticipantId"),
                Name = reader.GetString("HomeParticipantName")
            };
            var awayParticipant = new Participant
            {
                Id = reader.GetInt32("AwayParticipantId"),
                Name = reader.GetString("AwayParticipantName")
            };
            var tournament = new Tournament
            {
                Id = reader.GetInt32("TournamentId"),
                Name = reader.IsDBNull("TournamentName") ? null : reader.GetString("TournamentName")
            };

            return new Match
            {
                Id = reader.GetInt32("Id"),
                TournamentId = reader.GetInt32("TournamentId"),
                HomeParticipantId = reader.GetInt32("HomeParticipantId"),
                AwayParticipantId = reader.GetInt32("AwayParticipantId"),
                HomeScore = reader.IsDBNull("HomeScore") ? null : reader.GetInt32("HomeScore"),
                AwayScore = reader.IsDBNull("AwayScore") ? null : reader.GetInt32("AwayScore"),
                PlayedAt = reader.IsDBNull("PlayedAt") ? null : reader.GetDateTime("PlayedAt"),
                IsCompleted = reader.GetBoolean("IsCompleted"),
                Type = (TournamentApp.Models.MatchType)reader.GetInt32("Type"),
                CreatedAt = reader.GetDateTime("CreatedAt"),
                HomeParticipant = homeParticipant,
                AwayParticipant = awayParticipant,
                Tournament = tournament
            };
        }

        return null;
    }

    public async Task<bool> UpdateMatchResultAsync(int matchId, int? homeScore, int? awayScore, bool isCompleted)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        var match = await GetMatchByIdAsync(matchId);
        if (match == null) return false;

        using var command = new SqlCommand("sp_UpdateMatchResult", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.AddWithValue("@MatchId", matchId);
        command.Parameters.AddWithValue("@HomeScore", (object?)homeScore ?? DBNull.Value);
        command.Parameters.AddWithValue("@AwayScore", (object?)awayScore ?? DBNull.Value);
        command.Parameters.AddWithValue("@IsCompleted", isCompleted);

        using var reader = await command.ExecuteReaderAsync();
        await reader.ReadAsync();
        var success = reader.GetInt32("RowsAffected") > 0;

        if (success && isCompleted)
        {
            if (match.Type == TournamentApp.Models.MatchType.Playoff)
            {
                try
                {
                    await GenerateFinalAsync(match.TournamentId);
                }
                catch
                {
                }
            }
            else if (match.Type == TournamentApp.Models.MatchType.Final)
            {
                await CompleteTournamentAsync(match.TournamentId);
            }
        }

        return success;
    }

    private async Task CompleteTournamentAsync(int tournamentId)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        int? winnerId = null;

        using var finalCommand = new SqlCommand(@"
                SELECT HomeParticipantId, AwayParticipantId, HomeScore, AwayScore
                FROM Matches 
                WHERE TournamentId = @TournamentId 
                    AND Type = 2 
                    AND IsCompleted = 1 
                    AND HomeScore IS NOT NULL 
                    AND AwayScore IS NOT NULL", connection);
        finalCommand.Parameters.AddWithValue("@TournamentId", tournamentId);

        using var finalReader = await finalCommand.ExecuteReaderAsync();
        if (await finalReader.ReadAsync())
        {
            var homeScore = finalReader.GetInt32("HomeScore");
            var awayScore = finalReader.GetInt32("AwayScore");
            var homeParticipantId = finalReader.GetInt32("HomeParticipantId");
            var awayParticipantId = finalReader.GetInt32("AwayParticipantId");

            if (homeScore > awayScore)
            {
                winnerId = homeParticipantId;
            }
            else if (awayScore > homeScore)
            {
                winnerId = awayParticipantId;
            }
        }
        finalReader.Close();

        if (winnerId == null)
        {
            using var standingsCommand = new SqlCommand(@"
                    SELECT TOP 1 ParticipantId 
                    FROM vw_TournamentStandings 
                    WHERE TournamentId = @TournamentId 
                    ORDER BY Points DESC, GoalDifference DESC, GoalsFor DESC", connection);
            standingsCommand.Parameters.AddWithValue("@TournamentId", tournamentId);

            var result = await standingsCommand.ExecuteScalarAsync();
            if (result != null)
            {
                winnerId = (int)result;
            }
        }

        if (winnerId.HasValue)
        {
            using var updateCommand = new SqlCommand(@"
                    UPDATE Tournaments 
                    SET IsCompleted = 1, WinnerId = @WinnerId 
                    WHERE Id = @TournamentId", connection);
            updateCommand.Parameters.AddWithValue("@TournamentId", tournamentId);
            updateCommand.Parameters.AddWithValue("@WinnerId", winnerId.Value);

            await updateCommand.ExecuteNonQueryAsync();
        }
    }

    public async Task<bool> GenerateFinalAsync(int tournamentId)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        using var command = new SqlCommand("sp_GenerateFinal", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.AddWithValue("@TournamentId", tournamentId);

        using var reader = await command.ExecuteReaderAsync();
        await reader.ReadAsync();
        var success = reader.GetInt32("Success");
        var errorMessage = reader.GetString("ErrorMessage");

        if (!string.IsNullOrEmpty(errorMessage))
            return false;

        return success == 1;
    }
}
