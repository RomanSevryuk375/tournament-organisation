using System.Globalization;
using Microsoft.AspNetCore.Mvc.Rendering;
using TournamentApp.Application.Services;
using TournamentApp.Domain.Enums;
using TournamentApp.Web.ViewModels.Common;

namespace TournamentApp.Web.ViewModels.Teams;

public sealed class TeamFormViewModel : BaseViewModel
{
    public string Name { get; set; } = string.Empty;
    public string Stars { get; set; } = "3.0";
    public int LeagueId { get; set; }
    public TeamGender Gender { get; set; } = TeamGender.Men;

    public List<SelectListItem> Leagues { get; set; } = [];
    public List<SelectListItem> StarOptions { get; set; } = [];

    public decimal ParsedStars =>
        decimal.TryParse(
            Stars?.Replace(',', '.'),
            NumberStyles.Number,
            CultureInfo.InvariantCulture,
            out var value)
            ? value
            : 0m;

    public CreateTeamRequest ToCreateRequest() => new(Name, ParsedStars, LeagueId);
    public UpdateTeamRequest ToUpdateRequest(int id) => new(id, Name, ParsedStars, LeagueId);
}
