using TournamentApp.Domain.Common;

namespace TournamentApp.Domain.Models.Tournaments;

public sealed partial class Tournament
{
    public Result AddParticipant(int participantId, string? teamName = null)
    {
        if (PlayoffGenerated)
        {
            return Result.Failure(nameof(TournamentParticipants),
                $"В плей-офф нельзя изменять количество участников.");
        }

        if (HasStarted)
        {
            return Result.Failure(nameof(TournamentParticipants),
               $"После начала турнира нельзя изменять количество участников.");
        }

        if (_tournamentParticipants.Count >= MAX_PARTICIPANTS)
        {
            return Result.Failure(nameof(TournamentParticipants),
                $"Максимум {MAX_PARTICIPANTS} участников.");
        }

        if (_tournamentParticipants.Any(x => x.ParticipantId == participantId))
        {
            return Result.Failure(nameof(TournamentParticipants),
                "Участник уже добавлен в турнир.");
        }

        var created = TournamentParticipant.Create(Id, participantId, teamName);
        if (created.IsFailure)
        {
            return created;
        }

        _tournamentParticipants.Add(created.Value);
        return Result.Success();
    }

    public Result RemoveParticipant(int participantId)
    {
        if (PlayoffGenerated)
        {
            return Result.Failure(nameof(TournamentParticipants),
                $"В плей-офф нельзя изменять количество участников.");
        }

        if (HasStarted)
        {
            return Result.Failure(nameof(TournamentParticipants),
               $"После начала турнира нельзя изменять количество участников.");
        }

        if (_tournamentParticipants.Count <= MIN_PARTICIPANTS)
        {
            return Result.Failure(nameof(TournamentParticipants),
                $"Достигнуто минимальное количество участников турнира ({MIN_PARTICIPANTS}).");
        }

        var entry = _tournamentParticipants.FirstOrDefault(x => x.ParticipantId == participantId);
        if (entry is null)
        {
            return Result.Failure(nameof(TournamentParticipants),
                "Участник не найден в турнире.");
        }

        _tournamentParticipants.Remove(entry);
        return Result.Success();
    }

    public Result UpdateParticipant(int participantId, string? teamName = null)
    {
        if (IsCompleted)
        {
            return Result.Failure(nameof(TournamentParticipants),
                "Турнир уже завершен.");
        }

        var entry = _tournamentParticipants.FirstOrDefault(x => x.ParticipantId == participantId);
        if (entry is null)
        {
            return Result.Failure(nameof(TournamentParticipants),
                "Участник не найден в турнире.");
        }

        return entry.UpdateTeam(teamName);
    }
}
