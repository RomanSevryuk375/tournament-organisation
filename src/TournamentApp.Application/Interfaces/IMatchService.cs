using TournamentApp.Domain.Models;

namespace TournamentApp.Application.Interfaces;

public interface IMatchService
{
    Task<bool> GenerateFinalAsync(int tournamentId);
    Task<Match?> GetMatchByIdAsync(int matchId);
    Task<List<Match>> GetTournamentMatchesAsync(int tournamentId);
    Task<bool> UpdateMatchResultAsync(int matchId, int? homeScore, int? awayScore, bool isCompleted);
}