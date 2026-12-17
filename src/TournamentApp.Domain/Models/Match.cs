using TournamentApp.Domain.Common;
using TournamentApp.Domain.Enums;
using TournamentApp.Domain.Models.Tournaments;
using MatchType = TournamentApp.Domain.Enums.MatchType;

namespace TournamentApp.Domain.Models;

public sealed class Match
{
    private Match(
        int tournamentId,
        int homeParticipantId,
        int awayParticipantId,
        MatchType type)
    {
        TournamentId = tournamentId;
        HomeParticipantId = homeParticipantId;
        AwayParticipantId = awayParticipantId;
        Type = type;
        IsCompleted = false;
        CreatedAt = DateTime.Now;
    }

#pragma warning disable CS8618
    private Match() { }
#pragma warning restore CS8618

    public int Id { get; private set; }

    public int TournamentId { get; private set; }
    public Tournament Tournament { get; private set; } = null!;

    public int HomeParticipantId { get; private set; }
    public Participant HomeParticipant { get; private set; } = null!;

    public int AwayParticipantId { get; private set; }
    public Participant AwayParticipant { get; private set; } = null!;

    public int? HomeScore { get; private set; }
    public int? AwayScore { get; private set; }

    public DateTime? PlayedAt { get; private set; }

    public bool IsCompleted { get; private set; }

    public MatchType Type { get; private set; } = MatchType.Group;

    public DateTime CreatedAt { get; private set; }

    public MatchResult Result
    {
        get
        {
            if (!IsCompleted || HomeScore == null || AwayScore == null)
            {
                return MatchResult.NotPlayed;
            }

            if (HomeScore > AwayScore)
            {
                return MatchResult.HomeWin;
            }

            if (AwayScore > HomeScore)
            {
                return MatchResult.AwayWin;
            }

            return MatchResult.Draw;
        }
    }

    public static Result<Match> Create(
        int tournamentId,
        int homeParticipantId,
        int awayParticipantId,
        MatchType type = MatchType.Group)
    {
        var errors = new List<DomainError>();

        if (tournamentId < 0)
        {
            errors.Add(new(nameof(TournamentId), "Некорректный идентификатор турнира."));
        }

        DomainValidators.ValidateId(
            homeParticipantId, errors,
            nameof(HomeParticipantId), "Некорректный домашний участник.");

        DomainValidators.ValidateId(
            awayParticipantId, errors,
            nameof(AwayParticipantId), "Некорректный гостевой участник.");

        if (homeParticipantId > 0 && homeParticipantId == awayParticipantId)
        {
            errors.Add(new(nameof(AwayParticipantId), "Участник не может играть сам с собой."));
        }

        DomainValidators.ValidateEnum(
            type, errors,
            nameof(Type), "Указан неверный тип матча.");

        return errors.Count > 0
            ? Result<Match>.Failure(errors)
            : Result<Match>.Success(new Match(tournamentId, homeParticipantId, awayParticipantId, type));
    }

    public Result RecordResult(int homeScore, int awayScore, DateTime? playedAt = null)
    {
        var errors = new List<DomainError>();

        if (homeScore < 0)
        {
            errors.Add(new(nameof(HomeScore), "Счёт не может быть отрицательным."));
        }

        if (awayScore < 0)
        {
            errors.Add(new(nameof(AwayScore), "Счёт не может быть отрицательным."));
        }

        if (errors.Count > 0)
        {
            return Common.Result.Failure(errors);
        }

        HomeScore = homeScore;
        AwayScore = awayScore;
        IsCompleted = true;
        PlayedAt = playedAt ?? DateTime.Now;

        return Common.Result.Success();
    }

    public void ResetResult()
    {
        HomeScore = null;
        AwayScore = null;
        PlayedAt = null;
        IsCompleted = false;
    }

    public int? GetWinnerId() => Result switch
    {
        MatchResult.HomeWin => HomeParticipantId,
        MatchResult.AwayWin => AwayParticipantId,
        _ => null
    };

    public int? GetLoserId() => Result switch
    {
        MatchResult.HomeWin => AwayParticipantId,
        MatchResult.AwayWin => HomeParticipantId,
        _ => null
    };
}
