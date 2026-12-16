using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;
using TournamentApp.Application.Interfaces;
using TournamentApp.Domain.Models;
using TournamentApp.Domain.Models.Tournaments;

namespace TournamentApp.Application.Services;

public class TournamentService(IConfiguration configuration) : ITournamentService
{
    private readonly string _connectionString = configuration.GetConnectionString("DefaultConnection") ??
                           throw new ArgumentException("Connection string not found");

    public async Task<List<Tournament>> GetAllTournamentsAsync(int? participantCount = null, IReadOnlyCollection<int>? participantIds = null)
    {
        var tournaments = new List<Tournament>();
        var tournamentDict = new Dictionary<int, Tournament>();

        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        using var command = new SqlCommand("sp_GetAllTournaments", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.AddWithValue("@ParticipantCount", (object?)participantCount ?? DBNull.Value);
        command.Parameters.AddWithValue("@ParticipantIds", participantIds is { Count: > 0 } ? string.Join(",", participantIds.Distinct()) : DBNull.Value);

        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            var tournamentId = reader.GetInt32("Id");

            if (!tournamentDict.ContainsKey(tournamentId))
            {
                var tournament = new Tournament
                {
                    Id = tournamentId,
                    Name = reader.IsDBNull("Name") ? null : reader.GetString("Name"),
                    StartDate = reader.GetDateTime("StartDate"),
                    EndDate = reader.IsDBNull("EndDate") ? null : reader.GetDateTime("EndDate"),
                    Description = reader.IsDBNull("Description") ? null : reader.GetString("Description"),
                    Type = (Tournament.TournamentType)reader.GetInt32("Type"),
                    Gender = (Tournament.TeamGender)reader.GetInt32("Gender"),
                    MatchesPerOpponent = reader.GetInt32("MatchesPerOpponent"),
                    IsCompleted = reader.GetBoolean("IsCompleted"),
                    PlayoffGenerated = reader.GetBoolean("PlayoffGenerated"),
                    WinnerId = reader.IsDBNull("WinnerId") ? null : reader.GetInt32("WinnerId"),
                    CreatedAt = reader.GetDateTime("CreatedAt"),
                    TournamentParticipants = new List<Participant>()
                };

                tournamentDict[tournamentId] = tournament;
                tournaments.Add(tournament);
            }


            if (!reader.IsDBNull("ParticipantId"))
            {
                var participant = new Participant
                {
                    Id = reader.GetInt32("ParticipantId"),
                    Name = reader.GetString("ParticipantName"),
                    Email = reader.IsDBNull("ParticipantEmail") ? null : reader.GetString("ParticipantEmail"),
                    Phone = reader.IsDBNull("ParticipantPhone") ? null : reader.GetString("ParticipantPhone"),
                    CreatedAt = reader.GetDateTime("ParticipantCreatedAt")
                };

                var tournamentParticipant = new Participant
                {
                    TournamentId = tournamentId,
                    ParticipantId = participant.Id,
                    Participant = participant,
                    JoinedAt = reader.GetDateTime("JoinedAt")
                };

                tournamentDict[tournamentId].TournamentParticipants.Add(tournamentParticipant);
            }

            var currentTournament = tournamentDict[tournamentId];
            if (!reader.IsDBNull("WinnerId") && currentTournament.Winner == null)
            {
                var winnerId = reader.GetInt32("WinnerId");
                var winnerParticipant = currentTournament.TournamentParticipants.FirstOrDefault(tp => tp.ParticipantId == winnerId);
                if (winnerParticipant != null)
                {
                    currentTournament.Winner = winnerParticipant.Participant;
                }
                else
                {
                    try
                    {
                        if (!reader.IsDBNull("WinnerName"))
                        {
                            currentTournament.Winner = new Participant
                            {
                                Id = winnerId,
                                Name = reader.GetString("WinnerName")
                            };
                        }
                    }
                    catch (InvalidOperationException)
                    {
                    }
                }
            }
        }

        return tournaments;
    }

    public async Task<Tournament?> GetTournamentByIdAsync(int id)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        using var command = new SqlCommand("sp_GetTournamentById", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.AddWithValue("@TournamentId", id);

        using var reader = await command.ExecuteReaderAsync();

        Tournament? tournament = null;


        if (await reader.ReadAsync())
        {
            tournament = new Tournament
            {
                Id = reader.GetInt32("Id"),
                Name = reader.IsDBNull("Name") ? null : reader.GetString("Name"),
                StartDate = reader.GetDateTime("StartDate"),
                EndDate = reader.IsDBNull("EndDate") ? null : reader.GetDateTime("EndDate"),
                Description = reader.IsDBNull("Description") ? null : reader.GetString("Description"),
                Type = (Tournament.TournamentType)reader.GetInt32("Type"),
                Gender = (Tournament.TeamGender)reader.GetInt32("Gender"),
                MatchesPerOpponent = reader.GetInt32("MatchesPerOpponent"),
                IsCompleted = reader.GetBoolean("IsCompleted"),
                PlayoffGenerated = reader.GetBoolean("PlayoffGenerated"),
                WinnerId = reader.IsDBNull("WinnerId") ? null : reader.GetInt32("WinnerId"),
                CreatedAt = reader.GetDateTime("CreatedAt"),
                TournamentParticipants = new List<Participant>(),
                Matches = new List<Match>()
            };

            if (!reader.IsDBNull("WinnerId"))
            {
                try
                {
                    if (!reader.IsDBNull("WinnerName"))
                    {
                        tournament.Winner = new Participant
                        {
                            Id = reader.GetInt32("WinnerId"),
                            Name = reader.GetString("WinnerName")
                        };
                    }
                }
                catch (InvalidOperationException)
                {
                }
            }
        }

        if (tournament == null) return null;


        if (await reader.NextResultAsync())
        {
            while (await reader.ReadAsync())
            {
                var participant = new Participant
                {
                    Id = reader.GetInt32("Id"),
                    Name = reader.GetString("Name"),
                    Email = reader.IsDBNull("Email") ? null : reader.GetString("Email"),
                    Phone = reader.IsDBNull("Phone") ? null : reader.GetString("Phone"),
                    CreatedAt = reader.GetDateTime("CreatedAt")
                };

                var tournamentParticipant = new Participant
                {
                    TournamentId = tournament.Id,
                    ParticipantId = participant.Id,
                    Participant = participant,
                    Tournament = tournament,
                    JoinedAt = reader.GetDateTime("JoinedAt"),
                    TeamName = reader.IsDBNull("TeamName") ? "Без команды" : reader.GetString("TeamName")
                };

                tournament.TournamentParticipants.Add(tournamentParticipant);
            }
        }

        if (tournament.WinnerId.HasValue && tournament.Winner == null)
        {
            var winner = tournament.TournamentParticipants
                .FirstOrDefault(tp => tp.ParticipantId == tournament.WinnerId.Value);
            if (winner != null)
            {
                tournament.Winner = winner.Participant;
            }
        }

        if (await reader.NextResultAsync())
        {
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
                    Type = (Domain.Enums.MatchType)reader.GetInt32("Type"),
                    CreatedAt = reader.GetDateTime("CreatedAt"),
                    Tournament = tournament,
                    HomeParticipant = homeParticipant,
                    AwayParticipant = awayParticipant
                };

                tournament.Matches.Add(match);
            }
        }

        return tournament;
    }

    public async Task<Tournament> CreateTournamentAsync(Tournament tournament, List<int> participantIds, Dictionary<int, string> teamNames)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        using var transaction = connection.BeginTransaction();
        try
        {

            using var createCommand = new SqlCommand("sp_CreateTournament", connection, transaction)
            {
                CommandType = CommandType.StoredProcedure
            };
            createCommand.Parameters.AddWithValue("@Name", (object?)tournament.Name ?? DBNull.Value);
            createCommand.Parameters.AddWithValue("@StartDate", tournament.StartDate);
            createCommand.Parameters.AddWithValue("@EndDate", (object?)tournament.EndDate ?? DBNull.Value);
            createCommand.Parameters.AddWithValue("@Description", (object?)tournament.Description ?? DBNull.Value);
            createCommand.Parameters.AddWithValue("@Type", (int)tournament.Type);
            createCommand.Parameters.AddWithValue("@Gender", (int)tournament.Gender);
            createCommand.Parameters.AddWithValue("@MatchesPerOpponent", tournament.MatchesPerOpponent);

            using var reader = await createCommand.ExecuteReaderAsync();
            await reader.ReadAsync();
            tournament.Id = reader.GetInt32("TournamentId");
            reader.Close();


            foreach (var pId in participantIds)
            {
                string teamName = teamNames.ContainsKey(pId) && !string.IsNullOrWhiteSpace(teamNames[pId])
                    ? teamNames[pId]
                    : "Без команды";

                using var participantsCommand = new SqlCommand("sp_AddSingleTournamentParticipant", connection, transaction)
                {
                    CommandType = CommandType.StoredProcedure
                };
                participantsCommand.Parameters.AddWithValue("@TournamentId", tournament.Id);
                participantsCommand.Parameters.AddWithValue("@ParticipantId", pId);
                participantsCommand.Parameters.AddWithValue("@TeamName", teamName);

                await participantsCommand.ExecuteNonQueryAsync();
            }


            using var matchesCommand = new SqlCommand("sp_CreateTournamentMatches", connection, transaction)
            {
                CommandType = CommandType.StoredProcedure
            };
            matchesCommand.Parameters.AddWithValue("@TournamentId", tournament.Id);
            matchesCommand.Parameters.AddWithValue("@MatchesPerOpponent", tournament.MatchesPerOpponent);
            await matchesCommand.ExecuteNonQueryAsync();

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }

        return tournament;
    }

    public async Task<bool> UpdateTournamentAsync(int id, Tournament tournament)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        using var command = new SqlCommand("sp_UpdateTournament", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.AddWithValue("@TournamentId", id);
        command.Parameters.AddWithValue("@Name", (object?)tournament.Name ?? DBNull.Value);
        command.Parameters.AddWithValue("@StartDate", tournament.StartDate);
        command.Parameters.AddWithValue("@EndDate", (object?)tournament.EndDate ?? DBNull.Value);
        command.Parameters.AddWithValue("@Description", (object?)tournament.Description ?? DBNull.Value);
        command.Parameters.AddWithValue("@Type", (int)tournament.Type);
        command.Parameters.AddWithValue("@Gender", (int)tournament.Gender);

        using var reader = await command.ExecuteReaderAsync();
        await reader.ReadAsync();
        return reader.GetInt32("RowsAffected") > 0;
    }

    public async Task<bool> DeleteTournamentAsync(int id)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        using var command = new SqlCommand("sp_DeleteTournament", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.AddWithValue("@TournamentId", id);

        using var reader = await command.ExecuteReaderAsync();
        await reader.ReadAsync();
        return reader.GetInt32("RowsAffected") > 0;
    }

    public async Task<bool> GeneratePlayoffAsync(int tournamentId)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        using var command = new SqlCommand("sp_GeneratePlayoff", connection)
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

    public async Task<bool> GenerateRandomGroupResultsAsync(int tournamentId)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        using var command = new SqlCommand("sp_GenerateRandomGroupResults", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.AddWithValue("@TournamentId", tournamentId);

        using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            var updatedMatches = reader.GetInt32("UpdatedMatches");
            return updatedMatches > 0;
        }

        return false;
    }
}
