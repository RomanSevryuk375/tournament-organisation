using TournamentApp.Domain.Models.Tournaments;

namespace TournamentApp.Application.Interfaces;

public interface ITournamentService
{
    Task<List<Tournament>> GetAllTournamentsAsync(int? participantCount = null, IReadOnlyCollection<int>? participantIds = null);
    Task<Tournament?> GetTournamentByIdAsync(int id);
    Task<Tournament> CreateTournamentAsync(Tournament tournament, List<int> participantIds, Dictionary<int, string> teamNames);
    Task<bool> UpdateTournamentAsync(int id, Tournament tournament);
    Task<bool> DeleteTournamentAsync(int id);
    Task<bool> GeneratePlayoffAsync(int tournamentId);
    Task<bool> GenerateRandomGroupResultsAsync(int tournamentId);
}