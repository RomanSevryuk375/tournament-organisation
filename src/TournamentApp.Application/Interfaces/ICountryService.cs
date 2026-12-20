using TournamentApp.Application.Services;
using TournamentApp.Domain.Common;
using TournamentApp.Domain.Enums;
using TournamentApp.Domain.Models;

namespace TournamentApp.Application.Interfaces;

public interface ICountryService
{
    Task<bool> CountryExistsAsync(
        int countryId,
        CancellationToken cancellationToken = default);

    Task<Result<Country>> CreateCountryAsync(
        CreateCountryRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<Country>> DeleteCountryAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<List<Country>> GetAllCountriesAsync(
        CancellationToken cancellationToken = default);

    Task<List<Country>> GetCountriesWithLeaguesAndTeamsAsync(
        TeamGender gender,
        CancellationToken cancellationToken = default);

    Task<Result<Country>> GetCountryByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<Result<Country>> UpdateCountryAsync(
        UpdateCountryRequest request,
        CancellationToken cancellationToken = default);
}