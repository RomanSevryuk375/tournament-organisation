using TournamentApp.Application.Services;
using TournamentApp.Domain.Enums;
using TournamentApp.Domain.Models;
using TournamentApp.Domain.Models.Tournaments;

namespace TournamentApp.Web.ViewModels.Tournaments;

public sealed class EditTournamentViewModel
{
    public int Id { get; set; }
    public DateTime StartDate { get; set; } = DateTime.Today;
    public TournamentType Type { get; set; }
    public TeamGender Gender { get; set; } = TeamGender.Men;
    public int MatchesPerOpponent { get; set; } = 1;
    public int PlayoffMatchesPerRound { get; set; } = 1;
    public bool HasThirdPlaceMatch { get; set; }

    public bool HasStarted { get; set; }
    public bool PlayoffGenerated { get; set; }
    public bool IsCompleted { get; set; }
    public string? ReturnUrl { get; set; }

    public List<EditableParticipantTeamViewModel> Participants { get; set; } = [];
    public List<Team> Teams { get; set; } = [];
    public List<League> Leagues { get; set; } = [];

    public static EditTournamentViewModel FromTournament(
        Tournament tournament,
        string? returnUrl) => new()
    {
        Id = tournament.Id,
        StartDate = tournament.StartDate,
        Type = tournament.Type,
        Gender = tournament.Gender,
        MatchesPerOpponent = tournament.MatchesPerOpponent,
        PlayoffMatchesPerRound = tournament.PlayoffMatchesPerRound,
        HasThirdPlaceMatch = tournament.HasThirdPlaceMatch,
        HasStarted = tournament.HasStarted,
        PlayoffGenerated = tournament.PlayoffGenerated,
        IsCompleted = tournament.IsCompleted,
        ReturnUrl = returnUrl,
        Participants = tournament.TournamentParticipants
            .OrderBy(tp => tp.Participant.Name)
            .Select(tp => new EditableParticipantTeamViewModel
            {
                ParticipantId = tp.ParticipantId,
                ParticipantName = tp.Participant.Name,
                TeamName = tp.TeamName
            })
            .ToList()
    };

    public UpdateTournamentRequest ToUpdateRequest(int id) => new(
        id,
        StartDate,
        Type,
        Gender,
        MatchesPerOpponent,
        HasThirdPlaceMatch,
        PlayoffMatchesPerRound,
        Participants
            .Select(p => new TournamentParticipantInput(p.ParticipantId, p.TeamName))
            .ToList());
}

public sealed class EditableParticipantTeamViewModel
{
    public int ParticipantId { get; set; }
    public string ParticipantName { get; set; } = string.Empty;
    public string? TeamName { get; set; }
}
