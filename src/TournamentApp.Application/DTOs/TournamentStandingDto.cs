namespace TournamentApp.Application.DTOs;

public sealed record TournamentStandingDto(
    int ParticipantId,
    string ParticipantName,
    string? TeamName,
    int MatchesPlayed,
    int Wins,
    int Draws,
    int Losses,
    int GoalsFor,
    int GoalsAgainst,
    int Points,
    int GoalDifference);
