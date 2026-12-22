using TournamentApp.Application.Services;
using TournamentApp.Domain.Common;
using TournamentApp.Domain.Models;

namespace TournamentApp.Application.Interfaces;

public interface ITeamService
{
    Task<Result<Team>> CreateTeamAsync(
        CreateTeamRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<Team>> DeleteTeamAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<List<Team>> GetAllTeamsWithLeagueAsync(
        CancellationToken cancellationToken = default);

    Task<Result<Team>> GetTeamByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<Result<Team>> UpdateTeamAsync(
        UpdateTeamRequest request,
        CancellationToken cancellationToken = default);
}
