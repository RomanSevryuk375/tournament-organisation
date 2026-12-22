using TournamentApp.Application.Services;
using MatchType = TournamentApp.Domain.Enums.MatchType;

namespace TournamentApp.Web.ViewModels.Matches;

public sealed class EditMatchResultViewModel
{
    public int MatchId { get; set; }
    public int TournamentId { get; set; }
    public string TournamentName { get; set; } = string.Empty;
    public string HomeParticipantName { get; set; } = string.Empty;
    public string AwayParticipantName { get; set; } = string.Empty;
    public string? HomeTeamName { get; set; }
    public string? AwayTeamName { get; set; }

    public int? HomeScore { get; set; }
    public int? AwayScore { get; set; }
    public bool IsCompleted { get; set; }
    public MatchType MatchType { get; set; }

    public UpdateMatchResultRequest ToRequest() => new(MatchId, HomeScore, AwayScore, IsCompleted);
}
