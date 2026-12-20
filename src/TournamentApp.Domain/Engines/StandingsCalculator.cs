using TournamentApp.Domain.Enums;
using TournamentApp.Domain.Models.Tournaments;
using MatchType = TournamentApp.Domain.Enums.MatchType;

namespace TournamentApp.Domain.Engines;

public static class StandingsCalculator
{
    public static IReadOnlyList<StandingRow> Calculate(Tournament tournament)
    {
        var standings = tournament.TournamentParticipants.ToDictionary(
            x => x.ParticipantId,
            p => new StandingRow
            {
                ParticipantId = p.ParticipantId,
                ParticipantName = p.TeamName
            });

        var validMatches = tournament.Matches.Where(x =>
            x.Type is MatchType.Group &&
            x.IsCompleted &&
            x.HomeScore.HasValue &&
            x.AwayScore.HasValue);

        foreach (var match in validMatches)
        {
            if (!standings.TryGetValue(match.HomeParticipantId, out var homeStandings) ||
                !standings.TryGetValue(match.AwayParticipantId, out var awayStandings))
            {
                continue;
            }

            homeStandings.MatchesPlayed++;
            awayStandings.MatchesPlayed++;

            var homeScore = match.HomeScore!.Value;
            var awayScore = match.AwayScore!.Value;

            homeStandings.GoalsFor += homeScore;
            homeStandings.GoalsAgainst += awayScore;

            awayStandings.GoalsFor += awayScore;
            awayStandings.GoalsAgainst += homeScore;

            switch (match.Result)
            {
                case MatchResult.HomeWin:
                    homeStandings.Wins++;
                    homeStandings.Points += 3;
                    awayStandings.Losses++;
                    break;

                case MatchResult.AwayWin:
                    awayStandings.Wins++;
                    awayStandings.Points += 3;
                    homeStandings.Losses++;
                    break;

                case MatchResult.Draw:
                    awayStandings.Draws++;
                    awayStandings.Points++;
                    homeStandings.Draws++;
                    homeStandings.Points++;
                    break;
            }
        }

        return standings.Values
            .OrderByDescending(x => x.Points)
            .ThenByDescending(x => x.GoalDifference)
            .ThenByDescending(x => x.GoalsFor)
            .ThenBy(x => x.ParticipantId)
            .ToList()
            .AsReadOnly();
    }

    public static void GenerateRandomGroupResults(Tournament tournament)
    {
        var unCompletedMatches = tournament.Matches.Where(m =>
            m.Type is MatchType.Group &&
            !m.IsCompleted);
        foreach (var match in unCompletedMatches)
        {
            match.RecordResult(
                homeScore: Random.Shared.Next(0, 6),
                awayScore: Random.Shared.Next(0, 6),
                null);
        }
    }
}

public sealed record StandingRow
{
    public int ParticipantId { get; internal set; }
    public string? ParticipantName { get; internal set; }
    public int MatchesPlayed { get; internal set; }
    public int Wins { get; internal set; }
    public int Draws { get; internal set; }
    public int Losses { get; internal set; }
    public int GoalsFor { get; internal set; }
    public int GoalsAgainst { get; internal set; }
    public int GoalDifference => GoalsFor - GoalsAgainst;
    public int Points { get; internal set; }
}
