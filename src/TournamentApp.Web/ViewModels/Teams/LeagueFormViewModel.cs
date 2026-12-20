using Microsoft.AspNetCore.Mvc.Rendering;
using TournamentApp.Application.Services;
using TournamentApp.Domain.Enums;
using TournamentApp.Web.ViewModels.Common;

namespace TournamentApp.Web.ViewModels.Teams;

public sealed class LeagueFormViewModel : BaseViewModel
{
    public string Name { get; set; } = string.Empty;
    public int CountryId { get; set; }
    public TeamGender Gender { get; set; } = TeamGender.Men;

    public List<SelectListItem> Countries { get; set; } = [];

    public CreateLeagueRequest ToCreateRequest() => new(Name, CountryId, Gender);
    public UpdateLeagueRequest ToUpdateRequest(int id) => new(id, Name, CountryId, Gender);
}
