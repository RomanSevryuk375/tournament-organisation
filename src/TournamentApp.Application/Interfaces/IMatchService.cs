using TournamentApp.Application.Services;
using TournamentApp.Domain.Common;
using TournamentApp.Domain.Models;

namespace TournamentApp.Application.Interfaces;

public interface IMatchService
{
    Task<Result<Match>> GetMatchByIdAsync(
        int matchId,
        CancellationToken cancellationToken = default);

    Task<List<Match>> GetTournamentMatchesAsync(
        int tournamentId,
        CancellationToken cancellationToken = default);

    Task<Result> UpdateMatchResultAsync(
        UpdateMatchResultRequest request,
        CancellationToken cancellationToken = default);

    Task<Result> GeneratePlayoffAsync(
        int tournamentId,
        CancellationToken cancellationToken = default);

    Task<Result> RegeneratePlayoffAsync(
        int tournamentId,
        CancellationToken cancellationToken = default);

    Task<Result> GenerateFinalAsync(
        int tournamentId,
        CancellationToken cancellationToken = default);

    Task<Result> GenerateRandomGroupResultsAsync(
        int tournamentId,
        CancellationToken cancellationToken = default);
}
