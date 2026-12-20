using Microsoft.EntityFrameworkCore;
using TournamentApp.Application.Interfaces;
using TournamentApp.Application.Persistence;
using TournamentApp.Domain.Common;
using TournamentApp.Domain.Enums;
using TournamentApp.Domain.Models;

namespace TournamentApp.Application.Services;

public sealed class LeagueService(
    TournamentDbContext context,
    ICountryService countryService) : ILeagueService
{
    private readonly TournamentDbContext _context = context;
    private readonly ICountryService _countryService = countryService;

    public Task<List<League>> GetAllLeaguesWithCountryAsync(
        CancellationToken cancellationToken = default)
    {
        return _context.Leagues
            .Include(l => l.Country)
            .OrderBy(l => l.Country!.Name)
            .ThenBy(l => l.Name)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public Task<List<League>> GetLeaguesByGenderAsync(
        TeamGender gender,
        CancellationToken cancellationToken = default)
    {
        return _context.Leagues
            .Include(l => l.Country)
            .Where(l => l.Gender == gender)
            .OrderBy(l => l.Country!.Name)
            .ThenBy(l => l.Name)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<Result<League>> GetLeagueByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var existing = await _context.Leagues.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (existing is null)
        {
            return Result<League>.Failure(string.Empty,
                $"Лига с Id {id} не найдена.");
        }

        return Result<League>.Success(existing);
    }

    public async Task<Result<League>> CreateLeagueAsync(
        CreateLeagueRequest request,
        CancellationToken cancellationToken = default)
    {
        if (!await _countryService.CountryExistsAsync(request.CountryId, cancellationToken))
        {
            return Result<League>.Failure(nameof(League.CountryId),
                "Выберите существующую страну.");
        }

        var result = League.Create(request.Name, request.CountryId, request.TeamGender);
        if (result.IsFailure)
        {
            return result;
        }

        if (await HasDuplicateByNameAsync(
            result.Value.Name,
            result.Value.CountryId,
            result.Value.Gender,
            excludeId: null,
            cancellationToken))
        {
            return Result<League>.Failure(nameof(League.Name),
                "Лига с таким именем уже существует в этой стране.");
        }

        _context.Leagues.Add(result.Value);
        await _context.SaveChangesAsync(cancellationToken);

        return result;
    }

    public async Task<Result<League>> UpdateLeagueAsync(
        UpdateLeagueRequest request,
        CancellationToken cancellationToken = default)
    {
        if (!await _countryService.CountryExistsAsync(request.CountryId, cancellationToken))
        {
            return Result<League>.Failure(nameof(League.CountryId),
                "Выберите существующую страну.");
        }

        var existing = await _context.Leagues
            .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
        if (existing is null)
        {
            return Result<League>.Failure(string.Empty,
                $"Лига с Id {request.Id} не найдена.");
        }

        var result = existing.Update(request.Name, request.CountryId, request.TeamGender);
        if (result.IsFailure)
        {
            return Result<League>.Failure(result.Errors);
        }

        if (await HasDuplicateByNameAsync(
            existing.Name,
            existing.CountryId,
            existing.Gender,
            excludeId: existing.Id,
            cancellationToken))
        {
            return Result<League>.Failure(nameof(League.Name),
                "Лига с таким именем уже существует в этой стране.");
        }

        await _context.SaveChangesAsync(cancellationToken);

        return Result<League>.Success(existing);
    }

    public async Task<Result<League>> DeleteLeagueAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var existing = await _context.Leagues
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (existing is null)
        {
            return Result<League>.Failure(string.Empty,
                $"Лига с Id {id} не найдена.");
        }

        _context.Leagues.Remove(existing);
        await _context.SaveChangesAsync(cancellationToken);
        return Result<League>.Success(existing);
    }

    public Task<bool> LeagueExistsAsync(
        int leagueId,
        CancellationToken cancellation = default)
    {
        return _context.Leagues.AnyAsync(c => c.Id == leagueId, cancellation);
    }

    private Task<bool> HasDuplicateByNameAsync(
        string normalizedName,
        int countryId,
        TeamGender gender,
        int? excludeId = null,
        CancellationToken cancellationToken = default)
    {
        return _context.Leagues.AnyAsync(
            x => x.Name == normalizedName
              && x.CountryId == countryId
              && x.Gender == gender
              && (!excludeId.HasValue || x.Id != excludeId.Value),
            cancellationToken);
    }
}

public sealed record CreateLeagueRequest(string Name, int CountryId, TeamGender TeamGender);

public sealed record UpdateLeagueRequest(int Id, string Name, int CountryId, TeamGender TeamGender);
