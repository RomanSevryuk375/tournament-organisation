using Microsoft.EntityFrameworkCore;
using TournamentApp.Application.Interfaces;
using TournamentApp.Application.Persistence;
using TournamentApp.Domain.Common;
using TournamentApp.Domain.Engines;
using TournamentApp.Domain.Enums;
using TournamentApp.Domain.Models.Tournaments;

namespace TournamentApp.Application.Services;

public sealed class TournamentService(TournamentDbContext context) : ITournamentService
{
    private readonly TournamentDbContext _context = context;

    public Task<List<Tournament>> GetAllTournamentsAsync(
        TournamentFilterRequest? filter = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Tournaments
            .AsNoTracking()
            .Include(t => t.Winner)
            .Include(t => t.TournamentParticipants)
                .ThenInclude(tp => tp.Participant)
            .AsSplitQuery();

        if (filter is not null)
        {
            if (filter.ParticipantCounts is { Count: > 0 })
            {
                var counts = filter.ParticipantCounts.Where(c => c > 0).Distinct().ToList();
                if (counts.Count > 0)
                {
                    query = query.Where(t => counts.Contains(t.TournamentParticipants.Count));
                }
            }

            if (filter.Type.HasValue)
            {
                var type = filter.Type.Value;
                query = query.Where(t => t.Type == type);
            }

            if (filter.Gender.HasValue)
            {
                var gender = filter.Gender.Value;
                query = query.Where(t => t.Gender == gender);
            }

            if (filter.ParticipantIds is { Count: > 0 })
            {
                foreach (var participantId in filter.ParticipantIds.Where(id => id > 0).Distinct())
                {
                    var pid = participantId;
                    query = query.Where(t => t.TournamentParticipants.Any(tp => tp.ParticipantId == pid));
                }
            }
        }

        return query
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<Result<Tournament>> GetTournamentByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var existing = await _context.Tournaments
            .AsNoTracking()
            .AsSplitQuery()
            .Include(t => t.Winner)
            .Include(t => t.TournamentParticipants)
                .ThenInclude(tp => tp.Participant)
            .Include(t => t.Matches)
                .ThenInclude(m => m.HomeParticipant)
            .Include(t => t.Matches)
                .ThenInclude(m => m.AwayParticipant)
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

        if (existing is null)
        {
            return Result<Tournament>.Failure(string.Empty,
                $"Турнир с Id {id} не найден.");
        }

        return Result<Tournament>.Success(existing);
    }

    public async Task<Result<Tournament>> CreateTournamentAsync(
        CreateTournamentRequest request,
        CancellationToken cancellationToken = default)
    {
        var createResult = Tournament.Create(
            request.StartDate,
            request.Type,
            request.Gender,
            request.MatchesPerOpponent,
            request.HasThirdPlaceMatch,
            request.PlayoffMatchesPerRound);
        if (createResult.IsFailure)
        {
            return createResult;
        }

        var tournament = createResult.Value;

        if (request.Participants is null ||
            request.Participants.Count < Tournament.MIN_PARTICIPANTS ||
            request.Participants.Count > Tournament.MAX_PARTICIPANTS)
        {
            return Result<Tournament>.Failure(nameof(Tournament.TournamentParticipants),
                $"Выберите от {Tournament.MIN_PARTICIPANTS} до {Tournament.MAX_PARTICIPANTS} участников.");
        }

        var distinctIds = request.Participants
            .Select(p => p.ParticipantId)
            .Where(id => id > 0)
            .Distinct()
            .ToList();

        var existingCount = await _context.Participants
            .CountAsync(p => distinctIds.Contains(p.Id), cancellationToken);
        if (existingCount != distinctIds.Count)
        {
            return Result<Tournament>.Failure(nameof(Tournament.TournamentParticipants),
                "Один или несколько выбранных участников не найдены.");
        }

        foreach (var item in request.Participants)
        {
            var addParticipantResult = tournament.AddParticipant(item.ParticipantId, item.TeamName);
            if (addParticipantResult.IsFailure)
            {
                return Result<Tournament>.Failure(addParticipantResult.Errors);
            }
        }

        var scheduleResult = ScheduleGenerator.Generate(tournament);
        if (scheduleResult.IsFailure)
        {
            return Result<Tournament>.Failure(scheduleResult.Errors);
        }

        foreach (var match in scheduleResult.Value)
        {
            var addMatchResult = tournament.AddMatch(match);
            if (addMatchResult.IsFailure)
            {
                return Result<Tournament>.Failure(addMatchResult.Errors);
            }
        }

        _context.Tournaments.Add(tournament);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<Tournament>.Success(tournament);
    }

    public async Task<Result<Tournament>> UpdateTournamentAsync(
        UpdateTournamentRequest request,
        CancellationToken cancellationToken = default)
    {
        var existing = await _context.Tournaments
            .Include(t => t.TournamentParticipants)
            .Include(t => t.Matches)
            .FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken);
        if (existing is null)
        {
            return Result<Tournament>.Failure(string.Empty,
                $"Турнир с Id {request.Id} не найден.");
        }

        var updateResult = existing.Update(
            request.StartDate,
            request.Type,
            request.Gender,
            request.MatchesPerOpponent,
            request.HasThirdPlaceMatch,
            request.PlayoffMatchesPerRound);
        if (updateResult.IsFailure)
        {
            return Result<Tournament>.Failure(updateResult.Errors);
        }

        if (request.ParticipantTeams is not null)
        {
            foreach (var item in request.ParticipantTeams)
            {
                var teamResult = existing.UpdateParticipant(item.ParticipantId, item.TeamName);
                if (teamResult.IsFailure)
                {
                    return Result<Tournament>.Failure(teamResult.Errors);
                }
            }
        }

        await _context.SaveChangesAsync(cancellationToken);

        return Result<Tournament>.Success(existing);
    }

    public async Task<Result<Tournament>> DeleteTournamentAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var existing = await _context.Tournaments
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
        if (existing is null)
        {
            return Result<Tournament>.Failure(string.Empty,
                $"Турнир с Id {id} не найден.");
        }

        _context.Tournaments.Remove(existing);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<Tournament>.Success(existing);
    }
}

public sealed record TournamentFilterRequest(
    IReadOnlyCollection<int>? ParticipantCounts = null,
    IReadOnlyCollection<int>? ParticipantIds = null,
    TournamentType? Type = null,
    TeamGender? Gender = null);

public sealed record TournamentParticipantInput(
    int ParticipantId,
    string? TeamName = null);

public sealed record CreateTournamentRequest(
    DateTime StartDate,
    TournamentType Type,
    TeamGender Gender,
    int MatchesPerOpponent,
    bool HasThirdPlaceMatch,
    IReadOnlyCollection<TournamentParticipantInput> Participants,
    int PlayoffMatchesPerRound = 1);

public sealed record UpdateTournamentRequest(
    int Id,
    DateTime StartDate,
    TournamentType Type,
    TeamGender Gender,
    int MatchesPerOpponent,
    bool HasThirdPlaceMatch,
    int PlayoffMatchesPerRound = 1,
    IReadOnlyCollection<TournamentParticipantInput>? ParticipantTeams = null);
