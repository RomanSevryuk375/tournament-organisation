using TournamentApp.Application.Services;
using TournamentApp.Domain.Enums;
using TournamentApp.Domain.Models;

namespace TournamentApp.Web.ViewModels.Tournaments;

public sealed class CreateTournamentViewModel
{
    public DateTime StartDate { get; set; } = DateTime.Today;
    public TournamentType Type { get; set; }
    public TeamGender Gender { get; set; } = TeamGender.Men;
    public int MatchesPerOpponent { get; set; } = 1;
    public int PlayoffMatchesPerRound { get; set; } = 1;
    public bool HasThirdPlaceMatch { get; set; }
    public List<int> ParticipantIds { get; set; } = [];
    public Dictionary<int, string?> TeamNames { get; set; } = [];

    public List<Participant> AvailableParticipants { get; set; } = [];
    public List<Team> Teams { get; set; } = [];
    public List<League> Leagues { get; set; } = [];

    public CreateTournamentRequest ToCreateRequest() => new(
        StartDate,
        Type,
        Gender,
        MatchesPerOpponent,
        HasThirdPlaceMatch,
        ParticipantIds
            .Select(id => new TournamentParticipantInput(
                id,
                TeamNames.TryGetValue(id, out var team) ? team : null))
            .ToList(),
        PlayoffMatchesPerRound);
}
