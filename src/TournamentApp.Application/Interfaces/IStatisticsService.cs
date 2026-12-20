using TournamentApp.Application.DTOs;
using TournamentApp.Domain.Common;

namespace TournamentApp.Application.Interfaces;

public interface IStatisticsService
{
    Task<Result<List<TournamentStandingDto>>> GetTournamentStandingsAsync(
        int tournamentId,
        CancellationToken cancellationToken = default);

    Task<List<ParticipantStatistics>> GetAllParticipantsStatisticsAsync(
        CancellationToken cancellationToken = default);

    Task<Result<ParticipantStatistics>> GetParticipantStatisticsAsync(
        int participantId,
        CancellationToken cancellationToken = default);

    Task<List<HeadToHeadStatistics>> GetHeadToHeadStatisticsAsync(
        int topMatchesPerPair = 3,
        CancellationToken cancellationToken = default);

    Task<RecordsStatistics> GetRecordsStatisticsAsync(
        int top = 10,
        CancellationToken cancellationToken = default);
}
