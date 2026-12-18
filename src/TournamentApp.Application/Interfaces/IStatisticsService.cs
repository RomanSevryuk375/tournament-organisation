using TournamentApp.Application.DTOs;
using TournamentApp.Domain.Models;

namespace TournamentApp.Application.Interfaces;

public interface IStatisticsService
{
    Task<List<HeadToHeadStatistics>> GetHeadToHeadStatisticsAsync();
    Task<ParticipantStatistics> GetParticipantStatisticsAsync(int participantId);
    Task<List<ParticipantStanding>> GetTournamentStandingsAsync(int tournamentId);
}