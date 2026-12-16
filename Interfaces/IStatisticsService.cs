using TournamentApp.Models;

namespace TournamentApp.Interfaces;

public interface IStatisticsService
{
    Task<List<HeadToHeadStatistics>> GetHeadToHeadStatisticsAsync();
    Task<ParticipantStatistics> GetParticipantStatisticsAsync(int participantId);
    Task<List<ParticipantStanding>> GetTournamentStandingsAsync(int tournamentId);
}