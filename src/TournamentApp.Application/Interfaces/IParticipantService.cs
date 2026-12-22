using TournamentApp.Application.Services;
using TournamentApp.Domain.Common;
using TournamentApp.Domain.Models;

namespace TournamentApp.Application.Interfaces;

public interface IParticipantService
{
    Task<List<Participant>> GetAllParticipantsAsync(
        CancellationToken cancellationToken = default);

    Task<Result<Participant>> GetParticipantByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<Result<Participant>> CreateParticipantAsync(
        CreateParticipantRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<Participant>> UpdateParticipantAsync(
        UpdateParticipantRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<Participant>> DeleteParticipantAsync(
        int id,
        CancellationToken cancellationToken = default);
}
