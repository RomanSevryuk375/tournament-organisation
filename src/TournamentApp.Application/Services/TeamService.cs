using Microsoft.EntityFrameworkCore;
using TournamentApp.Application.Interfaces;
using TournamentApp.Application.Persistence;
using TournamentApp.Domain.Models;
using TournamentApp.Domain.Models.Tournaments;

namespace TournamentApp.Application.Services;

public class TeamService(TournamentDbContext context) : ITeamService
{
    private readonly TournamentDbContext _context = context;

    public Task<List<Country>> GetCountriesWithLeaguesAndTeamsAsync(Tournament.TeamGender gender)
    {
        return _context.Countries
            .Include(c => c.Leagues
                .Where(l => l.Gender == gender)
                .OrderBy(l => l.Name))
            .ThenInclude(l => l.Teams
                .OrderByDescending(t => t.Stars)
                .ThenBy(t => t.Name))
            .OrderBy(c => c.Name)
            .AsNoTracking()
            .ToListAsync();
    }

    public Task<List<Country>> GetAllCountriesAsync()
    {
        return _context.Countries
            .OrderBy(c => c.Name)
            .AsNoTracking()
            .ToListAsync();
    }

    public Task<Country?> GetCountryByIdAsync(int id) => _context.Countries.FindAsync(id).AsTask();

    public async Task<Country> CreateCountryAsync(Country country)
    {
        country.Name = country.Name.Trim();
        _context.Countries.Add(country);
        await _context.SaveChangesAsync();
        return country;
    }

    public async Task<Country?> UpdateCountryAsync(int id, Country country)
    {
        var existing = await _context.Countries.FindAsync(id);
        if (existing == null)
        {
            return null;
        }

        existing.Name = country.Name.Trim();
        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<Country?> DeleteCountryAsync(int id)
    {
        var country = await _context.Countries.FindAsync(id);
        if (country == null)
        {
            return null;
        }

        _context.Countries.Remove(country);
        await _context.SaveChangesAsync();
        return country;
    }

    public Task<List<League>> GetLeaguesByGenderAsync(Tournament.TeamGender gender)
    {
        return _context.Leagues
            .Include(l => l.Country)
            .Where(l => l.Gender == gender)
            .OrderBy(l => l.Country!.Name)
            .ThenBy(l => l.Name)
            .AsNoTracking()
            .ToListAsync();
    }

    public Task<League?> GetLeagueByIdAsync(int id)
    {
        return _context.Leagues.FirstOrDefaultAsync(l => l.Id == id);
    }

    public Task<bool> CountryExistsAsync(int countryId)
    {
        return _context.Countries.AnyAsync(c => c.Id == countryId);
    }

    public async Task<League> CreateLeagueAsync(League league)
    {
        league.Name = league.Name.Trim();
        _context.Leagues.Add(league);
        await _context.SaveChangesAsync();
        return league;
    }

    public async Task<League?> UpdateLeagueAsync(int id, League league)
    {
        var existing = await _context.Leagues.FindAsync(id);
        if (existing == null)
        {
            return null;
        }

        existing.Name = league.Name.Trim();
        existing.CountryId = league.CountryId;
        existing.Gender = league.Gender;
        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<League?> DeleteLeagueAsync(int id)
    {
        var league = await _context.Leagues.FindAsync(id);
        if (league == null)
        {
            return null;
        }

        _context.Leagues.Remove(league);
        await _context.SaveChangesAsync();
        return league;
    }

    public Task<Team?> GetTeamByIdAsync(int id)
    {
        return _context.Teams
            .Include(t => t.League)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public Task<List<Team>> GetAllTeamsWithLeagueAsync()
    {
        return _context.Teams
            .Include(t => t.League)
            .ThenInclude(l => l!.Country)
            .OrderBy(t => t.Name)
            .AsNoTracking()
            .ToListAsync();
    }

    public Task<List<League>> GetAllLeaguesWithCountryAsync()
    {
        return _context.Leagues
            .Include(l => l.Country)
            .OrderBy(l => l.Country!.Name)
            .ThenBy(l => l.Name)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Team> CreateTeamAsync(Team team)
    {
        team.Name = team.Name.Trim();
        _context.Teams.Add(team);
        await _context.SaveChangesAsync();
        return team;
    }

    public async Task<Team> QuickCreateTeamAsync(int leagueId, string teamName, decimal stars)
    {
        var league = await _context.Leagues
            .Include(l => l.Country)
            .FirstOrDefaultAsync(l => l.Id == leagueId)
            ?? throw new InvalidOperationException("Выбранная лига не найдена.");

        var team = new Team
        {
            Name = teamName.Trim(),
            Stars = stars,
            LeagueId = league.Id,
            League = league
        };

        _context.Teams.Add(team);
        await _context.SaveChangesAsync();
        return team;
    }

    public async Task<Team?> UpdateTeamAsync(int id, Team team)
    {
        var existing = await _context.Teams.FindAsync(id);
        if (existing == null)
        {
            return null;
        }

        existing.Name = team.Name.Trim();
        existing.Stars = team.Stars;
        existing.LeagueId = team.LeagueId;
        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<Team?> DeleteTeamAsync(int id)
    {
        var team = await _context.Teams
            .Include(t => t.League)
            .FirstOrDefaultAsync(t => t.Id == id);
        if (team == null)
        {
            return null;
        }

        _context.Teams.Remove(team);
        await _context.SaveChangesAsync();
        return team;
    }

    public bool IsValidStars(decimal stars)
    {
        return stars >= 0.5m && stars <= 5.0m && (stars * 2) % 1 == 0;
    }
}
