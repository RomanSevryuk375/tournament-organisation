using TournamentApp.Domain.Models.Tournaments;
using Match = TournamentApp.Domain.Models.Match;
using MatchType = TournamentApp.Domain.Enums.MatchType;

namespace TournamentApp.Web.ViewModels.Tournaments;

public sealed class TournamentMatchesViewModel
{
    public Tournament Tournament { get; set; } = null!;
    public List<Match> Matches { get; set; } = [];

    public bool CanGeneratePlayoff => Tournament.CanGeneratePlayoff();

    public bool CanRegeneratePlayoff =>
        Tournament.PlayoffGenerated &&
        Matches.Any(m => m.Type is MatchType.Group) &&
        Matches.Where(m => m.Type is MatchType.Group).All(m => m.IsCompleted);

    public bool CanGenerateFinal =>
        Tournament.PlayoffGenerated &&
        Matches.Any(m => m.Type is MatchType.Playoff) &&
        Matches.Where(m => m.Type is MatchType.Playoff).All(m => m.IsCompleted) &&
        !Matches.Any(m => m.Type is MatchType.Final);

    public bool HasUncompletedGroupMatches =>
        Matches.Any(m => m.Type is MatchType.Group && !m.IsCompleted);
}
