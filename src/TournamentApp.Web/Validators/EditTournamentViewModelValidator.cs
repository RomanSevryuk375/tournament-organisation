using FluentValidation;
using TournamentApp.Domain.Models.Tournaments;
using TournamentApp.Web.ViewModels.Tournaments;

namespace TournamentApp.Web.Validators;

public sealed class EditTournamentViewModelValidator :
    AbstractValidator<EditTournamentViewModel>
{
    public EditTournamentViewModelValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0)
            .WithMessage("Некорректный идентификатор турнира.");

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

        RuleForEach(x => x.Participants).ChildRules(participant =>
        {
            participant.RuleFor(p => p.ParticipantId)
                .GreaterThan(0)
                .WithMessage("Некорректный идентификатор участника.");

            participant.RuleFor(p => p.TeamName!)
                .Must(name => name.Trim().Length <= TournamentParticipant.MAX_TEAM_NAME_LENGTH)
                .When(p => !string.IsNullOrWhiteSpace(p.TeamName))
                .WithMessage($"Название команды не может превышать {TournamentParticipant.MAX_TEAM_NAME_LENGTH} символов.");
        });
    }
}
