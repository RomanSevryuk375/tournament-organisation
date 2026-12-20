using Microsoft.EntityFrameworkCore;
using TournamentApp.Application.Interfaces;
using TournamentApp.Application.Persistence;
using TournamentApp.Domain.Common;
using TournamentApp.Domain.Enums;
using TournamentApp.Domain.Models;

namespace TournamentApp.Application.Services;

public sealed class CountryService(TournamentDbContext context) : ICountryService
{
    private readonly TournamentDbContext _context = context;

    public Task<List<Country>> GetAllCountriesAsync(
        CancellationToken cancellationToken = default)
    {
        return _context.Countries
            .OrderBy(c => c.Name)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public Task<List<Country>> GetCountriesWithLeaguesAndTeamsAsync(
        TeamGender gender,
        CancellationToken cancellationToken = default)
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
            .ToListAsync(cancellationToken);
    }

    public async Task<Result<Country>> GetCountryByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var existing = await _context.Countries.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (existing is null)
        {
            return Result<Country>.Failure(string.Empty,
                $"Страна с Id {id} не найдена.");
        }

        return Result<Country>.Success(existing);
    }

    public async Task<Result<Country>> CreateCountryAsync(
        CreateCountryRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = Country.Create(request.Name);
        if (result.IsFailure)
        {
            return result;
        }

        if (await HasDuplicateByNameAsync(result.Value.Name, null, cancellationToken))
        {
            return Result<Country>.Failure(nameof(Country.Name),
                $"Страна с таким именем уже существует.");
        }

        _context.Countries.Add(result.Value);
        await _context.SaveChangesAsync(cancellationToken);

        return result;
    }

    public async Task<Result<Country>> UpdateCountryAsync(
        UpdateCountryRequest request,
        CancellationToken cancellationToken = default)
    {
        var existing = await _context.Countries.FirstOrDefaultAsync(x =>
            x.Id == request.Id, cancellationToken);
        if (existing is null)
        {
            return Result<Country>.Failure(string.Empty,
                $"Страна с Id {request.Id} не найдена.");
        }

        var result = existing.Update(request.Name);
        if (result.IsFailure)
        {
            return Result<Country>.Failure(result.Errors);
        }

        if (await HasDuplicateByNameAsync(existing.Name, request.Id, cancellationToken))
        {
            return Result<Country>.Failure(nameof(Country.Name),
                $"Страна с таким именем уже существует.");
        }

        await _context.SaveChangesAsync(cancellationToken);

        return Result<Country>.Success(existing);
    }

    public async Task<Result<Country>> DeleteCountryAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var existing = await _context.Countries.FirstOrDefaultAsync(x =>
            x.Id == id, cancellationToken);
        if (existing is null)
        {
            return Result<Country>.Failure(string.Empty,
                $"Страна с Id {id} не найдена.");
        }

        _context.Countries.Remove(existing);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<Country>.Success(existing);
    }

    public Task<bool> CountryExistsAsync(
        int countryId,
        CancellationToken cancellation = default)
    {
        return _context.Countries.AnyAsync(c => c.Id == countryId, cancellation);
    }

    private Task<bool> HasDuplicateByNameAsync(
        string name,
        int? excludeId = null,
        CancellationToken cancellationToken = default)
    {
        return _context.Countries.AnyAsync(
            x => x.Name == name.Trim() &&
            (!excludeId.HasValue || x.Id != excludeId.Value), cancellationToken);
    }
}

public sealed record CreateCountryRequest(string Name);

public sealed record UpdateCountryRequest(int Id, string Name);