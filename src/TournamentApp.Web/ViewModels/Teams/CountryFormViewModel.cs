using TournamentApp.Application.Services;
using TournamentApp.Domain.Enums;
using TournamentApp.Web.ViewModels.Common;

namespace TournamentApp.Web.ViewModels.Teams;

public sealed class CountryFormViewModel : BaseViewModel
{
    public string Name { get; set; } = string.Empty;
    public TeamGender Gender { get; set; } = TeamGender.Men;

    public CreateCountryRequest ToCreateRequest() => new(Name);
    public UpdateCountryRequest ToUpdateRequest(int id) => new(id, Name);
}
