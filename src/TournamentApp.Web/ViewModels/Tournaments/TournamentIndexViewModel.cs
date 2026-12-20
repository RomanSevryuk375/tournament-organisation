using TournamentApp.Application.Services;
using TournamentApp.Domain.Enums;
using TournamentApp.Domain.Models;
using TournamentApp.Domain.Models.Tournaments;

namespace TournamentApp.Web.ViewModels.Tournaments;

public sealed class TournamentIndexViewModel
{
    public List<Tournament> Tournaments { get; set; } = [];
    public List<Participant> Participants { get; set; } = [];
    public int? SelectedParticipantCount { get; set; }
    public List<int> SelectedParticipantIds { get; set; } = [];
    public TournamentType? SelectedType { get; set; }
    public TeamGender? SelectedGender { get; set; }

    public bool HasFilters =>
        SelectedParticipantCount.HasValue ||
        SelectedParticipantIds.Count > 0 ||
        SelectedType.HasValue ||
        SelectedGender.HasValue;

    public TournamentFilterRequest ToFilterRequest() => new(
        SelectedParticipantCount,
        SelectedParticipantIds,
        SelectedType,
        SelectedGender);
}
