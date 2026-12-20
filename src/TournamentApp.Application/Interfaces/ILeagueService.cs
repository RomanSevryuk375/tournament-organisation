using TournamentApp.Application.Services;
using TournamentApp.Domain.Common;
using TournamentApp.Domain.Enums;
using TournamentApp.Domain.Models;

namespace TournamentApp.Application.Interfaces;

public interface ILeagueService
{
    Task<Result<League>> CreateLeagueAsync(
        CreateLeagueRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<League>> DeleteLeagueAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<List<League>> GetAllLeaguesWithCountryAsync(
        CancellationToken cancellationToken = default);

    Task<Result<League>> GetLeagueByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<List<League>> GetLeaguesByGenderAsync(
        TeamGender gender,
        CancellationToken cancellationToken = default);

    Task<Result<League>> UpdateLeagueAsync(
        UpdateLeagueRequest request,
        CancellationToken cancellationToken = default);

    Task<bool> LeagueExistsAsync(
       int leagueId,
       CancellationToken cancellation = default);
}