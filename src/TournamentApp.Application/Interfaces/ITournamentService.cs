using TournamentApp.Application.Services;
using TournamentApp.Domain.Common;
using TournamentApp.Domain.Models.Tournaments;

namespace TournamentApp.Application.Interfaces;

public interface ITournamentService
{
    Task<List<Tournament>> GetAllTournamentsAsync(
        TournamentFilterRequest? filter = null,
        CancellationToken cancellationToken = default);

    Task<Result<Tournament>> GetTournamentByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<Result<Tournament>> CreateTournamentAsync(
        CreateTournamentRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<Tournament>> UpdateTournamentAsync(
        UpdateTournamentRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<Tournament>> DeleteTournamentAsync(
        int id,
        CancellationToken cancellationToken = default);
}
