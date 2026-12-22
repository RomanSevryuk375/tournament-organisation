using TournamentApp.Application.Services;
using TournamentApp.Web.ViewModels.Common;

namespace TournamentApp.Web.ViewModels.Participants;

public sealed class ParticipantFormViewModel : BaseViewModel
{
    public string Name { get; set; } = string.Empty;
    public string? Email { get; set; } = string.Empty;
    public string? Phone { get; set; } = string.Empty;

    public CreateParticipantRequest ToCreateRequest() => new(Name, Email, Phone);
    public UpdateParticipantRequest ToUpdateRequest(int id) => new(id, Name, Email, Phone);
}
