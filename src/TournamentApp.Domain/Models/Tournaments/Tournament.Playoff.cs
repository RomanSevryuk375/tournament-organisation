using TournamentApp.Domain.Common;
using Match = TournamentApp.Domain.Models.Match;
using MatchType = TournamentApp.Domain.Enums.MatchType;

namespace TournamentApp.Domain.Models.Tournaments;

public sealed partial class Tournament
{
    public bool CanGeneratePlayoff() =>
        !PlayoffGenerated &&
        TournamentHelpers.AreGroupMatchesCompleted(_matches);

    public Result GeneratePlayoff(IEnumerable<Match> playoffMatches)
    {
        if (PlayoffGenerated)
        {
            return Result.Failure(nameof(PlayoffGenerated),
                "Плей-офф уже сгенерирован.");
        }

        if (!TournamentHelpers.AreGroupMatchesCompleted(_matches))
        {
            return Result.Failure(nameof(Matches),
                "Не все матчи группового этапа завершены.");
        }

        var matches = playoffMatches.ToList();

        var result = ValidatePlayoffMatches(matches);
        if (result.IsFailure)
        {
            return result;
        }

        _matches.AddRange(matches);
        PlayoffGenerated = true;

        return Result.Success();
    }

    public Result ResetPlayoff()
    {
        if (!PlayoffGenerated)
        {
            return Result.Failure(nameof(PlayoffGenerated),
                "Плей-офф ещё не был сгенерирован.");
        }

        _matches.RemoveAll(m => m.Type != MatchType.Group);
        PlayoffGenerated = false;
        IsCompleted = false;
        WinnerId = null;
        Winner = null;

        return Result.Success();
    }

    public void ResetFinalStage()
    {
        _matches.RemoveAll(m => m.Type is MatchType.Final or MatchType.ThirdPlace);
        ClearWinner();
    }

    public Result RegeneratePlayoff(IEnumerable<Match> playoffMatches)
    {
        if (!TournamentHelpers.AreGroupMatchesCompleted(_matches))
        {
            return Result.Failure(nameof(Matches),
                "Не все матчи группового этапа завершены.");
        }

        var matches = playoffMatches.ToList();
        var result = ValidatePlayoffMatches(matches);
        if (result.IsFailure)
        {
            return result;
        }

        if (PlayoffGenerated)
        {
            ResetPlayoff();
        }

        return GeneratePlayoff(matches);
    }

    private Result ValidatePlayoffMatches(List<Match> matches)
    {
        if (matches.Count == 0 ||
            matches.Any(x => x.Type is MatchType.Group))
        {
            return Result.Failure(nameof(Matches),
                "Некорректный список матчей плей-офф.");
        }

        foreach (var match in matches)
        {
            var result = ValidateMatchParticipants(match);
            if (result.IsFailure)
            {
                return result;
            }
        }

        return Result.Success();
    }
}
