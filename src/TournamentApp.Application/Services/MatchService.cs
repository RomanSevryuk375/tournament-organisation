using Microsoft.EntityFrameworkCore;
using TournamentApp.Application.Interfaces;
using TournamentApp.Application.Persistence;
using TournamentApp.Domain.Common;
using TournamentApp.Domain.Engines;
using TournamentApp.Domain.Models.Tournaments;
using Match = TournamentApp.Domain.Models.Match;
using MatchType = TournamentApp.Domain.Enums.MatchType;

namespace TournamentApp.Application.Services;

public sealed class MatchService(TournamentDbContext context) : IMatchService
{
    private readonly TournamentDbContext _context = context;

    public async Task<List<Match>> GetTournamentMatchesAsync(
        int tournamentId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Matches
            .Where(x => x.TournamentId == tournamentId)
            .Include(m => m.HomeParticipant)
            .Include(m => m.AwayParticipant)
            .OrderBy(m => m.Type)
                .ThenBy(m => m.Id)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<Result<Match>> GetMatchByIdAsync(
        int matchId,
        CancellationToken cancellationToken = default)
    {
        var existing = await _context.Matches
            .Include(x => x.HomeParticipant)
            .Include(x => x.AwayParticipant)
            .Include(x => x.Tournament)
            .ThenInclude(t => t.TournamentParticipants)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == matchId, cancellationToken);
        if (existing is null)
        {
            return Result<Match>.Failure(string.Empty,
                $"Матч с Id {matchId} не найден.");
        }

        return Result<Match>.Success(existing);
    }

    public async Task<Result> UpdateMatchResultAsync(
        UpdateMatchResultRequest request,
        CancellationToken cancellationToken = default)
    {
        var tournament = await _context.Tournaments
            .Include(t => t.Matches)
            .Include(t => t.TournamentParticipants)
            .FirstOrDefaultAsync(t => t.Matches.Any(m => m.Id == request.MatchId), cancellationToken);

        var existing = tournament?.Matches.FirstOrDefault(m => m.Id == request.MatchId);
        if (tournament is null || existing is null)
        {
            return Result.Failure(string.Empty,
                $"Матч с Id {request.MatchId} не найден.");
        }

        if (!request.IsCompleted)
        {
            existing.ResetResult();
            if (existing.Type is MatchType.Playoff)
            {
                tournament.ResetFinalStage();
            }
            else if (IsDecidingMatch(existing) && (tournament.IsCompleted || tournament.WinnerId.HasValue))
            {
                tournament.ClearWinner();
            }

            await _context.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }

        if (!HasScore(request))
        {
            return Result.Failure(string.Empty,
                "Укажите счёт для завершённого матча.");
        }

        var result = existing.RecordResult(
            request.HomeScore!.Value,
            request.AwayScore!.Value,
            request.PlayedAt);
        if (result.IsFailure)
        {
            return result;
        }

        if (existing.Type is MatchType.Playoff)
        {
            var finalResult = SyncFinalStage(tournament);
            if (finalResult.IsFailure)
            {
                return finalResult;
            }
        }
        else if (IsDecidingMatch(existing))
        {
            var winnerResult = TryDetermineWinner(tournament);
            if (winnerResult.IsFailure)
            {
                return winnerResult;
            }
        }

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result> GeneratePlayoffAsync(
        int tournamentId,
        CancellationToken cancellationToken = default)
    {
        var tournament = await LoadTournamentForPlayoffAsync(tournamentId, cancellationToken);
        if (tournament is null)
        {
            return Result.Failure(string.Empty,
                $"Турнир с Id {tournamentId} не найден.");
        }

        if (!tournament.CanGeneratePlayoff())
        {
            return Result.Failure(string.Empty,
                $"Невозможно сгенерировать плей-офф для турнира с Id {tournamentId}.");
        }

        var playoffMatches = PlayoffGenerator.GeneratePlayoff(tournament);
        if (playoffMatches.IsFailure)
        {
            return playoffMatches;
        }

        var result = tournament.GeneratePlayoff(playoffMatches.Value);
        if (result.IsFailure)
        {
            return result;
        }

        await _context.SaveChangesAsync(cancellationToken);

        return result;
    }

    public async Task<Result> RegeneratePlayoffAsync(
        int tournamentId,
        CancellationToken cancellationToken = default)
    {
        var tournament = await LoadTournamentForPlayoffAsync(tournamentId, cancellationToken);
        if (tournament is null)
        {
            return Result.Failure(string.Empty,
                $"Турнир с Id {tournamentId} не найден.");
        }

        var playoffMatches = PlayoffGenerator.GeneratePlayoff(tournament);
        if (playoffMatches.IsFailure)
        {
            return playoffMatches;
        }

        var result = tournament.RegeneratePlayoff(playoffMatches.Value);
        if (result.IsFailure)
        {
            return result;
        }

        await _context.SaveChangesAsync(cancellationToken);

        return result;
    }

    public async Task<Result> GenerateFinalAsync(
        int tournamentId,
        CancellationToken cancellationToken = default)
    {
        var tournament = await LoadTournamentForPlayoffAsync(tournamentId, cancellationToken);
        if (tournament is null)
        {
            return Result.Failure(string.Empty,
                $"Турнир с Id {tournamentId} не найден.");
        }

        var finalMatches = PlayoffGenerator.GenerateFinalStage(tournament);
        if (finalMatches.IsFailure)
        {
            return finalMatches;
        }

        foreach (var match in finalMatches.Value)
        {
            var result = tournament.AddMatch(match);
            if (result.IsFailure)
            {
                return result;
            }
        }

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result> GenerateRandomGroupResultsAsync(
        int tournamentId,
        CancellationToken cancellationToken = default)
    {
        var tournament = await _context.Tournaments
            .Include(x => x.Matches)
            .FirstOrDefaultAsync(x => x.Id == tournamentId, cancellationToken);
        if (tournament is null)
        {
            return Result.Failure(string.Empty,
                $"Турнир с Id {tournamentId} не найден.");
        }

        StandingsCalculator.GenerateRandomGroupResults(tournament);

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    private Task<Tournament?> LoadTournamentForPlayoffAsync(
        int tournamentId,
        CancellationToken cancellationToken)
    {
        return _context.Tournaments
            .Include(x => x.Matches)
            .Include(x => x.TournamentParticipants)
            .FirstOrDefaultAsync(x => x.Id == tournamentId, cancellationToken);
    }

    private static bool IsDecidingMatch(Match existing)
    {
        return existing.Type is MatchType.Final or MatchType.ThirdPlace;
    }

    private static bool HasScore(UpdateMatchResultRequest request)
    {
        return request.HomeScore.HasValue && request.AwayScore.HasValue;
    }

    private static Result SyncFinalStage(Tournament tournament)
    {
        var existingFinal = tournament.Matches.FirstOrDefault(m => m.Type is MatchType.Final);
        var existingThirdPlace = tournament.Matches.FirstOrDefault(m => m.Type is MatchType.ThirdPlace);
        var hasFinalStage = existingFinal is not null || existingThirdPlace is not null;

        var outcome = PlayoffGenerator.ResolveSemifinalOutcome(tournament);
        if (outcome.IsFailure)
        {
            if (hasFinalStage)
            {
                tournament.ResetFinalStage();
            }

            return Result.Success();
        }

        if (hasFinalStage)
        {
            var finalMatches = existingFinal is not null &&
                MatchesPair(existingFinal, outcome.Value.Finalist1Id, outcome.Value.Finalist2Id);

            var thirdPlaceMatches = tournament.HasThirdPlaceMatch
                ? existingThirdPlace is not null &&
                  MatchesPair(existingThirdPlace, outcome.Value.Loser1Id, outcome.Value.Loser2Id)
                : existingThirdPlace is null;

            if (finalMatches && thirdPlaceMatches)
            {
                return Result.Success();
            }

            tournament.ResetFinalStage();
        }

        var finalStage = PlayoffGenerator.GenerateFinalStage(tournament);
        if (finalStage.IsSuccess)
        {
            foreach (var match in finalStage.Value)
            {
                var addResult = tournament.AddMatch(match);
                if (addResult.IsFailure)
                {
                    return addResult;
                }
            }
        }

        return Result.Success();
    }

    private static bool MatchesPair(Match match, int participantA, int participantB)
    {
        var minExisting = Math.Min(match.HomeParticipantId, match.AwayParticipantId);
        var maxExisting = Math.Max(match.HomeParticipantId, match.AwayParticipantId);
        var minExpected = Math.Min(participantA, participantB);
        var maxExpected = Math.Max(participantA, participantB);

        return minExisting == minExpected && maxExisting == maxExpected;
    }

    private static Result TryDetermineWinner(Tournament tournament)
    {
        var winner = PlayoffGenerator.DetermineWinner(tournament);
        if (winner.IsSuccess)
        {
            var setWinnerResult = tournament.SetWinner(winner.Value);
            if (setWinnerResult.IsFailure)
            {
                return setWinnerResult;
            }
        }
        else if (tournament.IsCompleted || tournament.WinnerId.HasValue)
        {
            tournament.ClearWinner();
        }

        return Result.Success();
    }
}

public sealed record UpdateMatchResultRequest(
    int MatchId,
    int? HomeScore,
    int? AwayScore,
    bool IsCompleted = true,
    DateTime? PlayedAt = null);
