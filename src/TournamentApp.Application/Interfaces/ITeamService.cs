using TournamentApp.Domain.Models;
using TournamentApp.Domain.Models.Tournaments;

namespace TournamentApp.Application.Interfaces;

public interface ITeamService
{
    Task<List<Country>> GetCountriesWithLeaguesAndTeamsAsync(Tournament.TeamGender gender);
    Task<List<Country>> GetAllCountriesAsync();
    Task<Country?> GetCountryByIdAsync(int id);
    Task<Country> CreateCountryAsync(Country country);
    Task<Country?> UpdateCountryAsync(int id, Country country);
    Task<Country?> DeleteCountryAsync(int id);

    Task<List<League>> GetLeaguesByGenderAsync(Tournament.TeamGender gender);
    Task<League?> GetLeagueByIdAsync(int id);
    Task<bool> CountryExistsAsync(int countryId);
    Task<League> CreateLeagueAsync(League league);
    Task<League?> UpdateLeagueAsync(int id, League league);
    Task<League?> DeleteLeagueAsync(int id);

    Task<Team?> GetTeamByIdAsync(int id);
    Task<List<Team>> GetAllTeamsWithLeagueAsync();
    Task<List<League>> GetAllLeaguesWithCountryAsync();
    Task<Team> CreateTeamAsync(Team team);
    Task<Team> QuickCreateTeamAsync(int leagueId, string teamName, decimal stars);
    Task<Team?> UpdateTeamAsync(int id, Team team);
    Task<Team?> DeleteTeamAsync(int id);

    bool IsValidStars(decimal stars);
}
