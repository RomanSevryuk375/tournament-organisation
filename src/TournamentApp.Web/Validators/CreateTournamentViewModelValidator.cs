using FluentValidation;
using TournamentApp.Domain.Models.Tournaments;
using TournamentApp.Web.ViewModels.Tournaments;

namespace TournamentApp.Web.Validators;

public sealed class CreateTournamentViewModelValidator :
    AbstractValidator<CreateTournamentViewModel>
{
    public CreateTournamentViewModelValidator()
    {
        RuleFor(x => x.StartDate)
            .Must(date => date.Date <= DateTime.Today)
            .WithMessage("Дата начала турнира не может быть в будущем.");

        RuleFor(x => x.Type)
            .IsInEnum()
            .WithMessage("Некорректный тип турнира.");

        RuleFor(x => x.Gender)
            .IsInEnum()
            .WithMessage("Некорректный пол категории.");

        RuleFor(x => x.MatchesPerOpponent)
            .InclusiveBetween(Tournament.MIN_MATCHES_COUNT, Tournament.MAX_MATCHES_COUNT)
            .WithMessage(
                $"Количество матчей против каждого соперника должно быть от {Tournament.MIN_MATCHES_COUNT} до {Tournament.MAX_MATCHES_COUNT}.");

        RuleFor(x => x.PlayoffMatchesPerRound)
            .InclusiveBetween(Tournament.MIN_MATCHES_COUNT, Tournament.MAX_MATCHES_COUNT)
            .WithMessage(
                $"Количество матчей в раунде плей-офф должно быть от {Tournament.MIN_MATCHES_COUNT} до {Tournament.MAX_MATCHES_COUNT}.");

        RuleFor(x => x.ParticipantIds)
            .NotEmpty()
            .WithMessage("Выберите участников турнира.")
            .Must(ids => ids.Count is >= Tournament.MIN_PARTICIPANTS and <= Tournament.MAX_PARTICIPANTS)
            .WithMessage(
                $"В турнире должно быть от {Tournament.MIN_PARTICIPANTS} до {Tournament.MAX_PARTICIPANTS} участников.")
            .Must(ids => ids.All(id => id > 0))
            .WithMessage("Некорректный идентификатор участника.")
            .Must(ids => ids.Distinct().Count() == ids.Count)
            .WithMessage("Участники турнира не должны повторяться.");

        When(x => x.TeamNames is not null, () =>
        {
            RuleForEach(x => x.TeamNames)
                .Must(entry =>
                    string.IsNullOrWhiteSpace(entry.Value) ||
                    entry.Value.Trim().Length <= TournamentParticipant.MAX_TEAM_NAME_LENGTH)
                .WithMessage($"Название команды не может превышать {TournamentParticipant.MAX_TEAM_NAME_LENGTH} символов.");
        });
    }
}
