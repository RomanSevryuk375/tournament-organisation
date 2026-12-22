using TournamentApp.Domain.Common;
using TournamentApp.Domain.Enums;

namespace TournamentApp.Domain.Models.Tournaments;

public sealed partial class Tournament
{
    public const int MIN_MATCHES_COUNT = 1;
    public const int MAX_MATCHES_COUNT = 5;
    public const int MAX_PARTICIPANTS = 6;
    public const int MIN_PARTICIPANTS = 2;
    public const int MAX_NAME_LENGTH = 100;

    private Tournament(
        DateTime startDate,
        TournamentType type,
        TeamGender gender,
        int matchesPerOpponent,
        int playoffMatchesPerRound,
        bool hasThirdPlaceMatch)
    {
        Name = startDate.ToString("dd.MM.yyyy");
        StartDate = startDate;
        Type = type;
        Gender = gender;
        MatchesPerOpponent = matchesPerOpponent;
        PlayoffMatchesPerRound = playoffMatchesPerRound;
        HasThirdPlaceMatch = hasThirdPlaceMatch;
        CreatedAt = DateTime.Now;
    }

#pragma warning disable CS8618 
    private Tournament() { }
#pragma warning restore CS8618 

    private readonly List<TournamentParticipant> _tournamentParticipants = [];
    private readonly List<Match> _matches = [];

    public int Id { get; private set; }
    public string Name { get; private set; }
    public DateTime StartDate { get; private set; }
    public TournamentType Type { get; private set; }
    public TeamGender Gender { get; private set; }
    public int MatchesPerOpponent { get; private set; }
    public int PlayoffMatchesPerRound { get; private set; } = 1;
    public bool IsCompleted { get; private set; } = false;
    public bool PlayoffGenerated { get; private set; } = false;
    public bool HasThirdPlaceMatch { get; private set; }
    public int? WinnerId { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public bool HasStarted => _matches.Count > 0 || PlayoffGenerated || IsCompleted;
    public Participant? Winner { get; private set; }

    public IReadOnlyCollection<TournamentParticipant> TournamentParticipants => _tournamentParticipants.AsReadOnly();
    public IReadOnlyCollection<Match> Matches => _matches.AsReadOnly();

    public static Result<Tournament> Create(
        DateTime startDate,
        TournamentType type, TeamGender gender,
        int matchesPerOpponent,
        bool hasThirdPlaceMatch,
        int playoffMatchesPerRound = 1)
    {
        var errors = TournamentHelpers.ValidateSettings(
            startDate,
            type, gender,
            matchesPerOpponent, playoffMatchesPerRound);

        return errors.Count > 0
            ? Result<Tournament>.Failure(errors)
            : Result<Tournament>.Success(new Tournament(
                startDate,
                type, gender,
                matchesPerOpponent, playoffMatchesPerRound,
                hasThirdPlaceMatch));
    }

    public Result Update(
        DateTime startDate,
        TournamentType type, TeamGender gender,
        int matchesPerOpponent,
        bool hasThirdPlaceMatch,
        int playoffMatchesPerRound = 1)
    {
        if (IsCompleted)
        {
            return Result.Failure(nameof(IsCompleted),
                "Турнир уже завершен.");
        }

        var errors = TournamentHelpers.ValidateSettings(
            startDate,
            type, gender,
            matchesPerOpponent, playoffMatchesPerRound);

        if (HasStarted && matchesPerOpponent != MatchesPerOpponent)
        {
            errors.Add(new(nameof(MatchesPerOpponent),
                "Нельзя менять количество встреч когда турнир начался."));
        }

        if (PlayoffGenerated && playoffMatchesPerRound != PlayoffMatchesPerRound)
        {
            errors.Add(new(nameof(PlayoffMatchesPerRound),
                "Нельзя менять количество матчей в плей-офф после его генерации."));
        }

        if (PlayoffGenerated && hasThirdPlaceMatch != HasThirdPlaceMatch)
        {
            errors.Add(new(nameof(HasThirdPlaceMatch),
                "Нельзя менять настройку матча за 3-е место после генерации плей-офф."));
        }

        if (errors.Count > 0)
        {
            return Result.Failure(errors);
        }

        Name = startDate.ToString("dd.MM.yyyy");
        StartDate = startDate;
        Type = type;
        Gender = gender;
        MatchesPerOpponent = matchesPerOpponent;
        PlayoffMatchesPerRound = playoffMatchesPerRound;
        HasThirdPlaceMatch = hasThirdPlaceMatch;

        return Result.Success();
    }

    public Result SetWinner(int participantId)
    {
        var errors = new List<DomainError>();

        DomainValidators.ValidateId(participantId, errors,
            nameof(WinnerId), "Неверный идентификатор победителя");

        if (errors.Count == 0 &&
            !_tournamentParticipants.Any(x => x.ParticipantId == participantId))
        {
            errors.Add(new(nameof(Winner),
                "Победителем не может быть команда не из этого турнира."));
        }

        if (errors.Count > 0)
        {
            return Result.Failure(errors);
        }

        IsCompleted = true;
        WinnerId = participantId;

        return Result.Success();
    }

    public void ClearWinner()
    {
        IsCompleted = false;
        WinnerId = null;
        Winner = null;
    }
}