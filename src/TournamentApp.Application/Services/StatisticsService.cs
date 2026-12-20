using Microsoft.EntityFrameworkCore;
using TournamentApp.Application.DTOs;
using TournamentApp.Application.Interfaces;
using TournamentApp.Application.Persistence;
using TournamentApp.Domain.Common;
using TournamentApp.Domain.Engines;

namespace TournamentApp.Application.Services;

public sealed class StatisticsService(TournamentDbContext context) : IStatisticsService
{
    private readonly TournamentDbContext _context = context;

    public async Task<Result<List<TournamentStandingDto>>> GetTournamentStandingsAsync(
        int tournamentId,
        CancellationToken cancellationToken = default)
    {
        var tournament = await _context.Tournaments
            .AsNoTracking()
            .AsSplitQuery()
            .Include(t => t.TournamentParticipants)
                .ThenInclude(tp => tp.Participant)
            .Include(t => t.Matches)
            .FirstOrDefaultAsync(t => t.Id == tournamentId, cancellationToken);

        if (tournament is null)
        {
            return Result<List<TournamentStandingDto>>.Failure(string.Empty,
                $"Турнир с Id {tournamentId} не найден.");
        }

        var participantInfo = tournament.TournamentParticipants.ToDictionary(
            tp => tp.ParticipantId,
            tp => (Name: tp.Participant.Name, TeamName: tp.TeamName));

        var standings = StandingsCalculator.Calculate(tournament)
            .Select(row =>
            {
                var info = participantInfo.GetValueOrDefault(row.ParticipantId);
                return new TournamentStandingDto(
                    row.ParticipantId,
                    info.Name ?? string.Empty,
                    info.TeamName,
                    row.MatchesPlayed,
                    row.Wins,
                    row.Draws,
                    row.Losses,
                    row.GoalsFor,
                    row.GoalsAgainst,
                    row.Points,
                    row.GoalDifference);
            })
            .ToList();

        return Result<List<TournamentStandingDto>>.Success(standings);
    }

    public Task<List<ParticipantStatistics>> GetAllParticipantsStatisticsAsync(
        CancellationToken cancellationToken = default)
    {
        return BuildAllParticipantsStatisticsAsync(preloadedMatches: null, cancellationToken);
    }

    private async Task<List<ParticipantStatistics>> BuildAllParticipantsStatisticsAsync(
        IReadOnlyCollection<MatchSummaryDto>? preloadedMatches,
        CancellationToken cancellationToken)
    {
        var participants = await _context.Participants
            .AsNoTracking()
            .Select(p => new { p.Id, p.Name })
            .ToListAsync(cancellationToken);

        var statsById = participants.ToDictionary(
            p => p.Id,
            p => new ParticipantStatistics
            {
                ParticipantId = p.Id,
                ParticipantName = p.Name
            });

        var participations = await _context.TournamentParticipants
            .AsNoTracking()
            .Select(tp => new
            {
                tp.ParticipantId,
                tp.TournamentId,
                IsWinner = tp.Tournament.WinnerId == tp.ParticipantId
            })
            .ToListAsync(cancellationToken);

        foreach (var entry in participations)
        {
            if (!statsById.TryGetValue(entry.ParticipantId, out var stats))
            {
                continue;
            }

            stats.TotalTournaments++;
            if (entry.IsWinner)
            {
                stats.TournamentsWon++;
            }
        }

        if (preloadedMatches is not null)
        {
            foreach (var match in preloadedMatches)
            {
                if (statsById.TryGetValue(match.HomeParticipantId, out var homeStats))
                {
                    ApplyMatchResult(homeStats, match.HomeScore, match.AwayScore);
                }

                if (statsById.TryGetValue(match.AwayParticipantId, out var awayStats))
                {
                    ApplyMatchResult(awayStats, match.AwayScore, match.HomeScore);
                }
            }
        }
        else
        {
            var matches = await _context.Matches
                .AsNoTracking()
                .Where(m => m.IsCompleted && m.HomeScore.HasValue && m.AwayScore.HasValue)
                .Select(m => new
                {
                    m.HomeParticipantId,
                    m.AwayParticipantId,
                    HomeScore = m.HomeScore!.Value,
                    AwayScore = m.AwayScore!.Value
                })
                .ToListAsync(cancellationToken);

            foreach (var match in matches)
            {
                if (statsById.TryGetValue(match.HomeParticipantId, out var homeStats))
                {
                    ApplyMatchResult(homeStats, match.HomeScore, match.AwayScore);
                }

                if (statsById.TryGetValue(match.AwayParticipantId, out var awayStats))
                {
                    ApplyMatchResult(awayStats, match.AwayScore, match.HomeScore);
                }
            }
        }

        return statsById.Values
            .OrderByDescending(s => s.WinPercentage)
            .ThenByDescending(s => s.TotalWins)
            .ThenBy(s => s.ParticipantName)
            .ToList();
    }

    public async Task<Result<ParticipantStatistics>> GetParticipantStatisticsAsync(
        int participantId,
        CancellationToken cancellationToken = default)
    {
        var participant = await _context.Participants
            .AsNoTracking()
            .Where(p => p.Id == participantId)
            .Select(p => new { p.Id, p.Name })
            .FirstOrDefaultAsync(cancellationToken);

        if (participant is null)
        {
            return Result<ParticipantStatistics>.Failure(string.Empty,
                $"Участник с Id {participantId} не найден.");
        }

        var stats = new ParticipantStatistics
        {
            ParticipantId = participant.Id,
            ParticipantName = participant.Name
        };

        var participations = await _context.TournamentParticipants
            .AsNoTracking()
            .Where(tp => tp.ParticipantId == participantId)
            .Select(tp => new
            {
                tp.TournamentId,
                IsWinner = tp.Tournament.WinnerId == participantId
            })
            .ToListAsync(cancellationToken);

        stats.TotalTournaments = participations.Count;
        stats.TournamentsWon = participations.Count(p => p.IsWinner);

        var matches = await _context.Matches
            .AsNoTracking()
            .Where(m =>
                m.IsCompleted &&
                m.HomeScore.HasValue &&
                m.AwayScore.HasValue &&
                (m.HomeParticipantId == participantId || m.AwayParticipantId == participantId))
            .Select(m => new
            {
                m.HomeParticipantId,
                HomeScore = m.HomeScore!.Value,
                AwayScore = m.AwayScore!.Value
            })
            .ToListAsync(cancellationToken);

        foreach (var match in matches)
        {
            var (scored, conceded) = match.HomeParticipantId == participantId
                ? (match.HomeScore, match.AwayScore)
                : (match.AwayScore, match.HomeScore);

            ApplyMatchResult(stats, scored, conceded);
        }

        return Result<ParticipantStatistics>.Success(stats);
    }

    public async Task<List<HeadToHeadStatistics>> GetHeadToHeadStatisticsAsync(
        int topMatchesPerPair = 3,
        CancellationToken cancellationToken = default)
    {
        var matches = await LoadCompletedMatchSummariesAsync(cancellationToken);

        var pairs = matches
            .GroupBy(m => (
                MinId: Math.Min(m.HomeParticipantId, m.AwayParticipantId),
                MaxId: Math.Max(m.HomeParticipantId, m.AwayParticipantId)))
            .Select(group =>
            {
                var p1Id = group.Key.MinId;
                var p2Id = group.Key.MaxId;
                var first = group.First();

                var (p1Name, p2Name) = first.HomeParticipantId == p1Id
                    ? (first.HomeParticipantName, first.AwayParticipantName)
                    : (first.AwayParticipantName, first.HomeParticipantName);

                var h2h = new HeadToHeadStatistics
                {
                    Participant1Id = p1Id,
                    Participant1Name = p1Name,
                    Participant2Id = p2Id,
                    Participant2Name = p2Name,
                    TotalMatches = group.Count(),
                    HighestScoringMatches = group
                        .OrderByDescending(m => m.TotalGoals)
                        .ThenByDescending(m => m.PlayedAt)
                        .ThenByDescending(m => m.MatchId)
                        .Take(Math.Max(0, topMatchesPerPair))
                        .ToList()
                };

                foreach (var match in group)
                {
                    var (p1Goals, p2Goals) = match.HomeParticipantId == p1Id
                        ? (match.HomeScore, match.AwayScore)
                        : (match.AwayScore, match.HomeScore);

                    h2h.Participant1Goals += p1Goals;
                    h2h.Participant2Goals += p2Goals;

                    if (p1Goals > p2Goals)
                    {
                        h2h.Participant1Wins++;
                    }
                    else if (p2Goals > p1Goals)
                    {
                        h2h.Participant2Wins++;
                    }
                    else
                    {
                        h2h.Draws++;
                    }
                }

                return h2h;
            })
            .OrderByDescending(h => h.TotalMatches)
            .ThenBy(h => h.Participant1Name)
            .ThenBy(h => h.Participant2Name)
            .ToList();

        return pairs;
    }

    public async Task<RecordsStatistics> GetRecordsStatisticsAsync(
        int top = 10,
        CancellationToken cancellationToken = default)
    {
        var takeCount = Math.Max(0, top);
        var matches = await LoadCompletedMatchSummariesAsync(cancellationToken);
        var participantStats = await BuildAllParticipantsStatisticsAsync(matches, cancellationToken);

        var participantMatchEntries = matches
            .SelectMany(m => new[]
            {
                new ParticipantMatchRecordDto(
                    m.MatchId,
                    m.TournamentId,
                    m.TournamentName,
                    m.HomeParticipantId,
                    m.HomeParticipantName,
                    m.AwayParticipantId,
                    m.AwayParticipantName,
                    m.HomeScore,
                    m.AwayScore,
                    m.PlayedAt),
                new ParticipantMatchRecordDto(
                    m.MatchId,
                    m.TournamentId,
                    m.TournamentName,
                    m.AwayParticipantId,
                    m.AwayParticipantName,
                    m.HomeParticipantId,
                    m.HomeParticipantName,
                    m.AwayScore,
                    m.HomeScore,
                    m.PlayedAt)
            })
            .ToList();

        return new RecordsStatistics
        {
            TopHighestScoringMatches = matches
                .Where(m => m.TotalGoals > 0)
                .OrderByDescending(m => m.TotalGoals)
                .ThenByDescending(m => m.PlayedAt)
                .Take(takeCount)
                .ToList(),

            TopBiggestWins = matches
                .Where(m => m.GoalMargin > 0)
                .OrderByDescending(m => m.GoalMargin)
                .ThenByDescending(m => m.TotalGoals)
                .ThenByDescending(m => m.PlayedAt)
                .Take(takeCount)
                .ToList(),

            TopGoalsScoredInMatch = participantMatchEntries
                .Where(e => e.GoalsScored > 0)
                .OrderByDescending(e => e.GoalsScored)
                .ThenBy(e => e.GoalsConceded)
                .ThenByDescending(e => e.PlayedAt)
                .Take(takeCount)
                .ToList(),

            TopGoalsConcededInMatch = participantMatchEntries
                .Where(e => e.GoalsConceded > 0)
                .OrderByDescending(e => e.GoalsConceded)
                .ThenBy(e => e.GoalsScored)
                .ThenByDescending(e => e.PlayedAt)
                .Take(takeCount)
                .ToList(),

            TopScorersOverall = participantStats
                .Where(p => p.TotalGoalsScored > 0)
                .OrderByDescending(p => p.TotalGoalsScored)
                .ThenBy(p => p.TotalMatches)
                .Take(takeCount)
                .ToList(),

            TopConcededOverall = participantStats
                .Where(p => p.TotalGoalsConceded > 0)
                .OrderByDescending(p => p.TotalGoalsConceded)
                .ThenBy(p => p.TotalMatches)
                .Take(takeCount)
                .ToList()
        };
    }

    private Task<List<MatchSummaryDto>> LoadCompletedMatchSummariesAsync(
        CancellationToken cancellationToken)
    {
        return _context.Matches
            .AsNoTracking()
            .Where(m => m.IsCompleted && m.HomeScore.HasValue && m.AwayScore.HasValue)
            .Select(m => new MatchSummaryDto(
                m.Id,
                m.TournamentId,
                m.Tournament.Name,
                m.HomeParticipantId,
                m.HomeParticipant.Name,
                m.AwayParticipantId,
                m.AwayParticipant.Name,
                m.HomeScore!.Value,
                m.AwayScore!.Value,
                m.Type,
                m.PlayedAt))
            .ToListAsync(cancellationToken);
    }

    private static void ApplyMatchResult(
        ParticipantStatistics stats,
        int goalsScored,
        int goalsConceded)
    {
        stats.TotalMatches++;
        stats.TotalGoalsScored += goalsScored;
        stats.TotalGoalsConceded += goalsConceded;

        if (goalsScored > goalsConceded)
        {
            stats.TotalWins++;
        }
        else if (goalsScored < goalsConceded)
        {
            stats.TotalLosses++;
        }
        else
        {
            stats.TotalDraws++;
        }
    }
}
