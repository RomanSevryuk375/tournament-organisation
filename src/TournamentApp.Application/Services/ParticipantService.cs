using Microsoft.EntityFrameworkCore;
using TournamentApp.Application.Interfaces;
using TournamentApp.Application.Persistence;
using TournamentApp.Domain.Common;
using TournamentApp.Domain.Models;

namespace TournamentApp.Application.Services;

public sealed class ParticipantService(TournamentDbContext context) : IParticipantService
{
    private readonly TournamentDbContext _context = context;

    public Task<List<Participant>> GetAllParticipantsAsync(
        CancellationToken cancellationToken = default)
    {
        return _context.Participants
            .OrderBy(p => p.Name)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<Result<Participant>> GetParticipantByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var existing = await _context.Participants
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        if (existing is null)
        {
            return Result<Participant>.Failure(string.Empty,
                $"Участник с Id {id} не найден.");
        }

        return Result<Participant>.Success(existing);
    }

    public async Task<Result<Participant>> CreateParticipantAsync(
        CreateParticipantRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = Participant.Create(request.Name, request.Email, request.Phone);
        if (result.IsFailure)
        {
            return result;
        }

        var uniquenessErrors = await ValidateUniquenessAsync(
            result.Value.Email,
            result.Value.Phone,
            excludeParticipantId: null,
            cancellationToken);
        if (uniquenessErrors.Count > 0)
        {
            return Result<Participant>.Failure(uniquenessErrors);
        }

        _context.Participants.Add(result.Value);
        await _context.SaveChangesAsync(cancellationToken);

        return result;
    }

    public async Task<Result<Participant>> UpdateParticipantAsync(
        UpdateParticipantRequest request,
        CancellationToken cancellationToken = default)
    {
        var existing = await _context.Participants
            .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);
        if (existing is null)
        {
            return Result<Participant>.Failure(string.Empty,
                $"Участник с Id {request.Id} не найден.");
        }

        var result = existing.Update(request.Name, request.Email, request.Phone);
        if (result.IsFailure)
        {
            return Result<Participant>.Failure(result.Errors);
        }

        var uniquenessErrors = await ValidateUniquenessAsync(
            existing.Email,
            existing.Phone,
            excludeParticipantId: existing.Id,
            cancellationToken);
        if (uniquenessErrors.Count > 0)
        {
            return Result<Participant>.Failure(uniquenessErrors);
        }

        await _context.SaveChangesAsync(cancellationToken);

        return Result<Participant>.Success(existing);
    }

    public async Task<Result<Participant>> DeleteParticipantAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var existing = await _context.Participants
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        if (existing is null)
        {
            return Result<Participant>.Failure(string.Empty,
                $"Участник с Id {id} не найден.");
        }

        var hasTournaments = await _context.TournamentParticipants.AnyAsync(tp =>
            tp.ParticipantId == id, cancellationToken);
        var hasMatches = await _context.Matches.AnyAsync(m =>
        m.HomeParticipantId == id || m.AwayParticipantId == id, cancellationToken);
        if (hasTournaments || hasMatches)
        {
            return Result<Participant>.Failure(string.Empty,
                "Невозможно удалить участника, который участвовал в турнирах или матчах.");
        }

        _context.Participants.Remove(existing);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<Participant>.Success(existing);
    }

    private async Task<List<DomainError>> ValidateUniquenessAsync(
        string? email,
        string? phone,
        int? excludeParticipantId,
        CancellationToken cancellationToken)
    {
        var errors = new List<DomainError>();

        if (email is not null &&
            await IsEmailTakenAsync(email, excludeParticipantId, cancellationToken))
        {
            errors.Add(new(nameof(Participant.Email),
                "Участник с таким email уже существует."));
        }

        if (phone is not null &&
            await IsPhoneTakenAsync(phone, excludeParticipantId, cancellationToken))
        {
            errors.Add(new(nameof(Participant.Phone),
                "Участник с таким телефоном уже существует."));
        }

        return errors;
    }

    private Task<bool> IsEmailTakenAsync(
        string email,
        int? excludeParticipantId,
        CancellationToken cancellationToken)
    {
        var normalized = email.ToLowerInvariant();

        return _context.Participants
            .AsNoTracking()
            .AnyAsync(p =>
                p.Email != null &&
                p.Email.Equals(normalized, StringComparison.CurrentCultureIgnoreCase) &&
                (!excludeParticipantId.HasValue || p.Id != excludeParticipantId.Value),
                cancellationToken);
    }

    private Task<bool> IsPhoneTakenAsync(
        string phone,
        int? excludeParticipantId,
        CancellationToken cancellationToken)
    {
        var digits = new string(phone.Where(char.IsDigit).ToArray());

        return _context.Participants
            .AsNoTracking()
            .AnyAsync(p =>
                p.Phone != null &&
                p.Phone.Replace(" ", "").Replace("(", "").Replace(")", "").Replace("-", "").Replace("+", "") == digits &&
                (!excludeParticipantId.HasValue || p.Id != excludeParticipantId.Value),
                cancellationToken);
    }
}

public sealed record CreateParticipantRequest(
    string Name,
    string? Email = null,
    string? Phone = null);

public sealed record UpdateParticipantRequest(
    int Id,
    string Name,
    string? Email = null,
    string? Phone = null);
