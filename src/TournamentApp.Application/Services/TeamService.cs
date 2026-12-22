using Microsoft.EntityFrameworkCore;
using TournamentApp.Application.Interfaces;
using TournamentApp.Application.Persistence;
using TournamentApp.Domain.Common;
using TournamentApp.Domain.Models;

namespace TournamentApp.Application.Services;

public sealed class TeamService(
    TournamentDbContext context,
    ILeagueService leagueService) : ITeamService
{
    private readonly TournamentDbContext _context = context;
    private readonly ILeagueService _leagueService = leagueService;

    public Task<List<Team>> GetAllTeamsWithLeagueAsync(
        CancellationToken cancellationToken = default)
    {
        return _context.Teams
            .Include(t => t.League)
            .ThenInclude(l => l!.Country)
            .OrderBy(t => t.Name)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<Result<Team>> GetTeamByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var existing = await _context.Teams
            .Include(t => t.League)
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
        if (existing is null)
        {
            return Result<Team>.Failure(string.Empty,
                $"Команда с Id {id} не найдена.");
        }

        return Result<Team>.Success(existing);
    }

    public async Task<Result<Team>> CreateTeamAsync(
        CreateTeamRequest request,
        CancellationToken cancellationToken = default)
    {
        if (!await _leagueService.LeagueExistsAsync(request.LeagueId, cancellationToken))
        {
            return Result<Team>.Failure(nameof(Team.LeagueId),
                "Выберите существующую лигу.");
        }

        var result = Team.Create(request.Name, request.Stars, request.LeagueId);
        if (result.IsFailure)
        {
            return result;
        }

        if (await HasDuplicateByNameAsync(
            result.Value.Name,
            result.Value.LeagueId,
            excludeId: null,
            cancellationToken))
        {
            return Result<Team>.Failure(nameof(Team.Name),
                "Команда с таким именем уже существует в этой лиге.");
        }

        _context.Teams.Add(result.Value);
        await _context.SaveChangesAsync(cancellationToken);

        var created = await _context.Teams
            .AsNoTracking()
            .Include(t => t.League)
            .ThenInclude(l => l.Country)
            .FirstAsync(t => t.Id == result.Value.Id, cancellationToken);

        return Result<Team>.Success(created);
    }

    public async Task<Result<Team>> UpdateTeamAsync(
        UpdateTeamRequest request,
        CancellationToken cancellationToken = default)
    {
        if (!await _leagueService.LeagueExistsAsync(request.LeagueId, cancellationToken))
        {
            return Result<Team>.Failure(nameof(Team.LeagueId),
                "Выберите существующую лигу.");
        }

        var existing = await _context.Teams
            .FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken);
        if (existing is null)
        {
            return Result<Team>.Failure(string.Empty,
                $"Команда с Id {request.Id} не найдена.");
        }

        var result = existing.Update(request.Name, request.Stars, request.LeagueId);
        if (result.IsFailure)
        {
            return Result<Team>.Failure(result.Errors);
        }

        if (await HasDuplicateByNameAsync(
            existing.Name,
            existing.LeagueId,
            excludeId: existing.Id,
            cancellationToken))
        {
            return Result<Team>.Failure(nameof(Team.Name),
                "Команда с таким именем уже существует в этой лиге.");
        }

        await _context.SaveChangesAsync(cancellationToken);

        var updated = await _context.Teams
            .AsNoTracking()
            .Include(t => t.League)
            .ThenInclude(l => l.Country)
            .FirstAsync(t => t.Id == existing.Id, cancellationToken);

        return Result<Team>.Success(updated);
    }

    public async Task<Result<Team>> DeleteTeamAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var existing = await _context.Teams
            .Include(t => t.League)
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
        if (existing is null)
        {
            return Result<Team>.Failure(string.Empty,
                $"Команда с Id {id} не найдена.");
        }

        _context.Teams.Remove(existing);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<Team>.Success(existing);
    }

    private Task<bool> HasDuplicateByNameAsync(
        string normalizedName,
        int leagueId,
        int? excludeId = null,
        CancellationToken cancellationToken = default)
    {
        return _context.Teams.AnyAsync(
            x => x.Name == normalizedName
              && x.LeagueId == leagueId
              && (!excludeId.HasValue || x.Id != excludeId.Value),
            cancellationToken);
    }
}

public sealed record CreateTeamRequest(string Name, decimal Stars, int LeagueId);
public sealed record UpdateTeamRequest(int Id, string Name, decimal Stars, int LeagueId);
