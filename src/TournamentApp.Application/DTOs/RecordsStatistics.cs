using MatchType = TournamentApp.Domain.Enums.MatchType;

namespace TournamentApp.Application.DTOs;

public sealed record MatchSummaryDto(
    int MatchId,
    int TournamentId,
    string TournamentName,
    int HomeParticipantId,
    string HomeParticipantName,
    int AwayParticipantId,
    string AwayParticipantName,
    int HomeScore,
    int AwayScore,
    MatchType MatchType,
    DateTime? PlayedAt)
{
    public int TotalGoals => HomeScore + AwayScore;
    public int GoalMargin => Math.Abs(HomeScore - AwayScore);
}

public sealed record ParticipantMatchRecordDto(
    int MatchId,
    int TournamentId,
    string TournamentName,
    int ParticipantId,
    string ParticipantName,
    int OpponentId,
    string OpponentName,
    int GoalsScored,
    int GoalsConceded,
    DateTime? PlayedAt);

public sealed class RecordsStatistics
{
    public IReadOnlyList<MatchSummaryDto> TopHighestScoringMatches { get; init; } = [];
    public IReadOnlyList<ParticipantMatchRecordDto> TopGoalsScoredInMatch { get; init; } = [];
    public IReadOnlyList<ParticipantMatchRecordDto> TopGoalsConcededInMatch { get; init; } = [];
    public IReadOnlyList<MatchSummaryDto> TopBiggestWins { get; init; } = [];
    public IReadOnlyList<ParticipantStatistics> TopScorersOverall { get; init; } = [];
    public IReadOnlyList<ParticipantStatistics> TopConcededOverall { get; init; } = [];
}
