using TournamentApp.Domain.Models;

namespace TournamentApp.Application.Interfaces;

public interface IParticipantService
{
    Task<Participant> CreateParticipantAsync(Participant participant);
    Task<bool> DeleteParticipantAsync(int id);
    Task<List<Participant>> GetAllParticipantsAsync();
    Task<Participant?> GetParticipantByIdAsync(int id);
    Task<bool> UpdateParticipantAsync(int id, Participant participant);
    Task<bool> IsEmailTakenAsync(string email, int? excludeParticipantId = null);
    Task<bool> IsPhoneTakenAsync(string phone, int? excludeParticipantId = null);
}