using TournamentApp.Application.DTOs;
using TournamentApp.Domain.Models.Tournaments;

namespace TournamentApp.Web.ViewModels.Tournaments;

public sealed class TournamentStandingsViewModel
{
    public Tournament Tournament { get; set; } = null!;
    public List<TournamentStandingDto> Standings { get; set; } = [];
}
