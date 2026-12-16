using TournamentApp.Domain.Common;
using Match = TournamentApp.Domain.Models.Match;
using MatchType = TournamentApp.Domain.Enums.MatchType;

namespace TournamentApp.Domain.Models.Tournaments;

public sealed partial class Tournament
{
    public Result AddMatch(Match match)
    {
        if (IsCompleted)
        {
            return Result.Failure(nameof(Matches),
                "Нельзя добавлять матчи в завершённый турнир.");
        }

        if (match.Type is MatchType.Group && PlayoffGenerated)
        {
            return Result.Failure(nameof(Matches),
                "Нельзя добавлять групповые матчи после старта плей-офф.");
        }

        var result = ValidateMatchParticipants(match);
        if (result.IsFailure)
        {
            return result;
        }

        _matches.Add(match);
        return Result.Success();
    }

    private Result ValidateMatchParticipants(Match match)
    {
        if (match.HomeParticipantId == match.AwayParticipantId)
        {
            return Result.Failure(nameof(Matches),
                "Участник не может играть сам с собой.");
        }

        var hasHome = _tournamentParticipants.Any(tp => tp.ParticipantId == match.HomeParticipantId);
        var hasAway = _tournamentParticipants.Any(tp => tp.ParticipantId == match.AwayParticipantId);
        if (!hasHome ||
            !hasAway)
        {
            return Result.Failure(nameof(Matches),
                "Оба участника матча должны быть из этого турнира.");
        }

        return Result.Success();
    }
}
