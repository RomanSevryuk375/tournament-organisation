using TournamentApp.Domain.Common;
using TournamentApp.Domain.Models;
using TournamentApp.Domain.Models.Tournaments;
using MatchType = TournamentApp.Domain.Enums.MatchType;

namespace TournamentApp.Domain.Engines;

public static class PlayoffGenerator
{
    public static Result<IReadOnlyList<Match>> GeneratePlayoff(Tournament tournament)
    {
        var standings = StandingsCalculator.Calculate(tournament);
        return GeneratePlayoff(tournament, standings);
    }

    public static Result<IReadOnlyList<Match>> GeneratePlayoff(
        Tournament tournament,
        IReadOnlyList<StandingRow> standings)
    {
        if (standings.Count < Tournament.MIN_PARTICIPANTS)
        {
            return Result<IReadOnlyList<Match>>.Failure(nameof(Tournament.TournamentParticipants),
                $"Для генерации плей-офф требуется минимум {Tournament.MIN_PARTICIPANTS} участника.");
        }

        var matches = new List<Match>();

        if (standings.Count < 4)
        {
            var finalResult = Match.Create(tournament.Id,
                standings[0].ParticipantId, standings[1].ParticipantId, MatchType.Final);
            if (finalResult.IsFailure)
            {
                return Result<IReadOnlyList<Match>>.Failure(finalResult.Errors);
            }

            matches.Add(finalResult.Value);
            return Result<IReadOnlyList<Match>>.Success(matches.AsReadOnly());
        }

        var pairs = new (int FirstId, int SecondId)[]
        {
            (standings[0].ParticipantId, standings[3].ParticipantId),
            (standings[1].ParticipantId, standings[2].ParticipantId)
        };

        foreach (var (firstId, secondId) in pairs)
        {
            for (var leg = 0; leg < tournament.PlayoffMatchesPerRound; leg++)
            {
                var (homeId, awayId) = leg % 2 == 0
                    ? (firstId, secondId)
                    : (secondId, firstId);

                var matchResult = Match.Create(tournament.Id, homeId, awayId, MatchType.Playoff);
                if (matchResult.IsFailure)
                {
                    return Result<IReadOnlyList<Match>>.Failure(matchResult.Errors);
                }

                matches.Add(matchResult.Value);
            }
        }

        return Result<IReadOnlyList<Match>>.Success(matches.AsReadOnly());
    }

    public static Result<SemifinalOutcome> ResolveSemifinalOutcome(Tournament tournament)
    {
        var playoffMatches = tournament.Matches
            .Where(m => m.Type is MatchType.Playoff)
            .ToList();

        if (playoffMatches.Count == 0)
        {
            return Result<SemifinalOutcome>.Failure(nameof(Tournament.Matches),
                "Матчи полуфинала не найдены.");
        }

        if (playoffMatches.Any(m => !m.IsCompleted || !m.HomeScore.HasValue || !m.AwayScore.HasValue))
        {
            return Result<SemifinalOutcome>.Failure(nameof(Tournament.Matches),
                "Не все матчи полуфинала завершены.");
        }

        var series = playoffMatches
            .GroupBy(m => (
                MinId: Math.Min(m.HomeParticipantId, m.AwayParticipantId),
                MaxId: Math.Max(m.HomeParticipantId, m.AwayParticipantId)))
            .ToList();

        if (series.Count != 2)
        {
            return Result<SemifinalOutcome>.Failure(nameof(Tournament.Matches),
                "Некорректное количество полуфинальных пар.");
        }

        var winners = new List<int>(2);
        var losers = new List<int>(2);

        foreach (var pair in series)
        {
            var participantA = pair.Key.MinId;
            var participantB = pair.Key.MaxId;
            var goalsA = 0;
            var goalsB = 0;

            foreach (var match in pair)
            {
                var homeGoals = match.HomeScore!.Value;
                var awayGoals = match.AwayScore!.Value;

                if (match.HomeParticipantId == participantA)
                {
                    goalsA += homeGoals;
                    goalsB += awayGoals;
                }
                else
                {
                    goalsA += awayGoals;
                    goalsB += homeGoals;
                }
            }

            if (goalsA == goalsB)
            {
                return Result<SemifinalOutcome>.Failure(nameof(Tournament.Matches),
                    "Ничья по итогам серии полуфинала. Для выхода в финал необходимо определить победителя.");
            }

            if (goalsA > goalsB)
            {
                winners.Add(participantA);
                losers.Add(participantB);
            }
            else
            {
                winners.Add(participantB);
                losers.Add(participantA);
            }
        }

        return Result<SemifinalOutcome>.Success(
            new SemifinalOutcome(winners[0], winners[1], losers[0], losers[1]));
    }

    public static Result<IReadOnlyList<Match>> GenerateFinalStage(Tournament tournament)
    {
        if (tournament.Matches.Any(m => m.Type is MatchType.Final))
        {
            return Result<IReadOnlyList<Match>>.Failure(nameof(Tournament.Matches),
                "Финал уже сгенерирован.");
        }

        var outcomeResult = ResolveSemifinalOutcome(tournament);
        if (outcomeResult.IsFailure)
        {
            return Result<IReadOnlyList<Match>>.Failure(outcomeResult.Errors);
        }

        var outcome = outcomeResult.Value;
        var resultMatches = new List<Match>(2);

        var finalMatch = Match.Create(tournament.Id, outcome.Finalist1Id, outcome.Finalist2Id, MatchType.Final);
        if (finalMatch.IsFailure)
        {
            return Result<IReadOnlyList<Match>>.Failure(finalMatch.Errors);
        }
        resultMatches.Add(finalMatch.Value);

        if (tournament.HasThirdPlaceMatch)
        {
            var thirdPlaceMatch = Match.Create(tournament.Id, outcome.Loser1Id, outcome.Loser2Id, MatchType.ThirdPlace);
            if (thirdPlaceMatch.IsFailure)
            {
                return Result<IReadOnlyList<Match>>.Failure(thirdPlaceMatch.Errors);
            }
            resultMatches.Add(thirdPlaceMatch.Value);
        }

        return Result<IReadOnlyList<Match>>.Success(resultMatches.AsReadOnly());
    }

    public static Result<int> DetermineWinner(Tournament tournament)
    {
        var finalMatch = tournament.Matches.FirstOrDefault(m => m.Type is MatchType.Final);
        if (finalMatch is null || !finalMatch.IsCompleted)
        {
            return Result<int>.Failure(nameof(Tournament.Matches),
                "Финальный матч ещё не завершён.");
        }

        if (tournament.HasThirdPlaceMatch)
        {
            var thirdPlaceMatch = tournament.Matches.FirstOrDefault(m => m.Type is MatchType.ThirdPlace);
            if (thirdPlaceMatch is not null && !thirdPlaceMatch.IsCompleted)
            {
                return Result<int>.Failure(nameof(Tournament.Matches),
                    "Матч за 3-е место ещё не завершён.");
            }
        }

        var winnerId = finalMatch.GetWinnerId();
        if (winnerId is null)
        {
            return Result<int>.Failure(nameof(Tournament.Matches),
                "Финал завершился вничью. Для завершения турнира необходимо определить победителя.");
        }

        return Result<int>.Success(winnerId.Value);
    }
}

public sealed record SemifinalOutcome(
    int Finalist1Id,
    int Finalist2Id,
    int Loser1Id,
    int Loser2Id);