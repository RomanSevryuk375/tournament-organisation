using TournamentApp.Application.Services;
using TournamentApp.Domain.Enums;
using TournamentApp.Domain.Models;
using TournamentApp.Domain.Models.Tournaments;

namespace TournamentApp.Web.ViewModels.Tournaments;

public sealed class TournamentIndexViewModel
{
    public List<Tournament> Tournaments { get; set; } = [];
    public List<Participant> Participants { get; set; } = [];
    public List<int> SelectedParticipantCounts { get; set; } = [];
    public List<int> SelectedParticipantIds { get; set; } = [];
    public TournamentType? SelectedType { get; set; }
    public TeamGender? SelectedGender { get; set; }

    public bool HasFilters =>
        SelectedParticipantCounts.Count > 0 ||
        SelectedParticipantIds.Count > 0 ||
        SelectedType.HasValue ||
        SelectedGender.HasValue;

    public int ActiveFilterCount =>
        SelectedParticipantCounts.Count +
        SelectedParticipantIds.Count +
        (SelectedType.HasValue ? 1 : 0) +
        (SelectedGender.HasValue ? 1 : 0);

    public TournamentFilterRequest ToFilterRequest() => new(
        SelectedParticipantCounts,
        SelectedParticipantIds,
        SelectedType,
        SelectedGender);
}
