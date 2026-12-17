using TournamentApp.Domain.Common;

namespace TournamentApp.Domain.Models.Tournaments;

public sealed class TournamentParticipant
{
    public const int MAX_TEAM_NAME_LENGTH = 100;

    private TournamentParticipant() { }

    private TournamentParticipant(
        int tournamentId,
        int participantId,
        string? teamName)
    {
        TournamentId = tournamentId;
        ParticipantId = participantId;
        TeamName = teamName;
        JoinedAt = DateTime.Now;
    }

    public int TournamentId { get; private set; }
    public Tournament Tournament { get; private set; } = null!;

    public int ParticipantId { get; private set; }
    public Participant Participant { get; private set; } = null!;

    public string? TeamName { get; private set; }
    public DateTime JoinedAt { get; private set; }

    internal static Result<TournamentParticipant> Create(
        int tournamentId,
        int participantId,
        string? teamName)
    {
        var errors = new List<DomainError>();

        DomainValidators.ValidateId(
            participantId, errors,
            nameof(ParticipantId), "Некорректный участник.");

        DomainValidators.ValidateName(
            teamName, errors, MAX_TEAM_NAME_LENGTH,
            nameof(TeamName), displayName: "Название команды",
            isRequired: false);

        return errors.Count > 0
            ? Result<TournamentParticipant>.Failure(errors)
            : Result<TournamentParticipant>.Success(
                new TournamentParticipant(tournamentId, participantId, NormalizeTeamName(teamName)));
    }

    internal Result UpdateTeam(string? teamName)
    {
        var errors = new List<DomainError>(1);

        DomainValidators.ValidateName(
            teamName, errors, MAX_TEAM_NAME_LENGTH,
            nameof(TeamName), displayName: "Название команды",
            isRequired: false);

        if (errors.Count > 0)
        {
            return Result.Failure(errors);
        }

        TeamName = NormalizeTeamName(teamName);
        return Result.Success();
    }

    private static string? NormalizeTeamName(string? teamName) =>
        string.IsNullOrWhiteSpace(teamName) ? null : teamName.Trim();

}