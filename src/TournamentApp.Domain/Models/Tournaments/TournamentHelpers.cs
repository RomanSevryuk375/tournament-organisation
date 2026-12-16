using TournamentApp.Domain.Common;
using TournamentApp.Domain.Enums;
using Match = TournamentApp.Domain.Models.Match;
using MatchType = TournamentApp.Domain.Enums.MatchType;

namespace TournamentApp.Domain.Models.Tournaments;

internal static class TournamentHelpers
{
    internal static List<DomainError> ValidateSettings(
        DateTime startDate,
        TournamentType type,
        TeamGender gender,
        int matchesPerOpponent,
        int playoffMatchesPerRound)
    {
        var errors = new List<DomainError>();

        if (startDate.Date > DateTime.Today)
        {
            errors.Add(new(nameof(Tournament.StartDate),
                "Дата начала не может быть в будущем."));
        }

        DomainValidators.ValidateEnum(type, errors, nameof(Tournament.Type), "Выбран неверный тип турнира");
        DomainValidators.ValidateEnum(gender, errors, nameof(Tournament.Gender), "Указан неверный гендер турнира");

        DomainValidators.ValidateRange(
            matchesPerOpponent,
            Tournament.MIN_MATCHES_COUNT,
            Tournament.MAX_MATCHES_COUNT,
            errors,
            nameof(Tournament.MatchesPerOpponent),
            "Количество встреч");

        DomainValidators.ValidateRange(
            playoffMatchesPerRound,
            Tournament.MIN_MATCHES_COUNT,
            Tournament.MAX_MATCHES_COUNT,
            errors,
            nameof(Tournament.PlayoffMatchesPerRound),
            "Количество матчей в плей-офф");

        return errors;
    }

    internal static bool AreGroupMatchesCompleted(IEnumerable<Match> matches)
    {
        return matches.Any(x => x.Type is MatchType.Group)
            && matches.Where(x => x.Type is MatchType.Group).All(x => x.IsCompleted);
    }
}