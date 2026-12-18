using TournamentApp.Domain.Common;
using TournamentApp.Domain.Models;
using TournamentApp.Domain.Models.Tournaments;

namespace TournamentApp.Domain.Engines;

public static class ScheduleGenerator
{
    public static Result<IReadOnlyList<Match>> Generate(Tournament tournament)
    {
        if (tournament.HasStarted)
        {
            return Result<IReadOnlyList<Match>>.Failure(nameof(Tournament.Matches),
                "Расписание уже сгенерировано.");
        }

        var count = tournament.TournamentParticipants.Count;
        if (count < Tournament.MIN_PARTICIPANTS || count > Tournament.MAX_PARTICIPANTS)
        {
            return Result<IReadOnlyList<Match>>.Failure(nameof(Tournament.TournamentParticipants),
                $"Количество участников должно быть " +
                $"от {Tournament.MIN_PARTICIPANTS} " +
                $"до {Tournament.MAX_PARTICIPANTS}.");
        }

        var ids = tournament.TournamentParticipants.Select(x => x.ParticipantId).ToList();
        var matches = new List<Match>();

        for (var cycle = 0; cycle < tournament.MatchesPerOpponent; cycle++)
        {
            for (var i = 0; i < ids.Count; i++)
            {
                for (var j = i + 1; j < ids.Count; j++)
                {
                    var (homeId, awayId) = cycle % 2 == 0
                        ? (ids[i], ids[j])
                        : (ids[j], ids[i]);

                    var matchResult = Match.Create(tournament.Id, homeId, awayId, Enums.MatchType.Group);
                    if (matchResult.IsFailure)
                    {
                        return Result<IReadOnlyList<Match>>.Failure(matchResult.Errors);
                    }

                    matches.Add(matchResult.Value);
                }
            }
        }

        return Result<IReadOnlyList<Match>>.Success(matches.AsReadOnly());
    }
}
