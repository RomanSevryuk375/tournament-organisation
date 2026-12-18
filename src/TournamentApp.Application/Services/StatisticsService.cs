using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;
using TournamentApp.Application.DTOs;
using TournamentApp.Application.Interfaces;
using TournamentApp.Domain.Models;

namespace TournamentApp.Application.Services;

public class StatisticsService(IConfiguration configuration) : IStatisticsService
{
    private readonly string _connectionString = configuration.GetConnectionString("DefaultConnection") ??
                           throw new ArgumentException("Connection string not found");

    public async Task<List<ParticipantStanding>> GetTournamentStandingsAsync(int tournamentId)
    {
        var standings = new List<ParticipantStanding>();

        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        using var command = new SqlCommand("sp_GetTournamentStandings", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.AddWithValue("@TournamentId", tournamentId);

        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            var standing = new ParticipantStanding
            {
                ParticipantId = reader.GetInt32("ParticipantId"),
                ParticipantName = reader.GetString("ParticipantName"),
                MatchesPlayed = reader.GetInt32("MatchesPlayed"),
                Wins = reader.GetInt32("Wins"),
                Draws = reader.GetInt32("Draws"),
                Losses = reader.GetInt32("Losses"),
                GoalsFor = reader.GetInt32("GoalsFor"),
                GoalsAgainst = reader.GetInt32("GoalsAgainst"),
                Points = reader.GetInt32("Points"),
                GoalDifference = reader.GetInt32("GoalDifference")
            };

            standings.Add(standing);
        }

        return standings;
    }

    public async Task<ParticipantStatistics> GetParticipantStatisticsAsync(int participantId)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        using var command = new SqlCommand("sp_GetParticipantStatistics", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.AddWithValue("@ParticipantId", participantId);

        using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return new ParticipantStatistics
            {
                ParticipantId = reader.GetInt32("ParticipantId"),
                ParticipantName = reader.GetString("ParticipantName"),
                TotalTournaments = reader.GetInt32("TotalTournaments"),
                TournamentsWon = reader.GetInt32("TournamentsWon"),
                TotalMatches = reader.GetInt32("TotalMatches"),
                TotalWins = reader.GetInt32("TotalWins"),
                TotalDraws = reader.GetInt32("TotalDraws"),
                TotalLosses = reader.GetInt32("TotalLosses"),
                TotalGoalsScored = reader.GetInt32("TotalGoalsScored"),
                TotalGoalsConceded = reader.GetInt32("TotalGoalsConceded")
            };
        }

        return new ParticipantStatistics();
    }

    public async Task<List<HeadToHeadStatistics>> GetHeadToHeadStatisticsAsync()
    {
        var headToHeadStats = new List<HeadToHeadStatistics>();

        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        using var command = new SqlCommand("sp_GetHeadToHeadStatistics", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            var stats = new HeadToHeadStatistics
            {
                Participant1Id = reader.GetInt32("Participant1Id"),
                Participant1Name = reader.GetString("Participant1Name"),
                Participant2Id = reader.GetInt32("Participant2Id"),
                Participant2Name = reader.GetString("Participant2Name"),
                TotalMatches = reader.GetInt32("TotalMatches"),
                Participant1Wins = reader.GetInt32("Participant1Wins"),
                Participant2Wins = reader.GetInt32("Participant2Wins"),
                Draws = reader.GetInt32("Draws"),
                Participant1Goals = reader.GetInt32("Participant1Goals"),
                Participant2Goals = reader.GetInt32("Participant2Goals")
            };

            headToHeadStats.Add(stats);
        }

        return headToHeadStats;
    }
}
