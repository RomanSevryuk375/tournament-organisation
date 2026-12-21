using FluentValidation;
using TournamentApp.Web.ViewModels.Matches;

namespace TournamentApp.Web.Validators;

public sealed class EditMatchResultViewModelValidator :
    AbstractValidator<EditMatchResultViewModel>
{
    public EditMatchResultViewModelValidator()
    {
        RuleFor(x => x.MatchId)
            .GreaterThan(0)
            .WithMessage("Некорректный идентификатор матча.");

        When(x => x.IsCompleted, () =>
        {
            RuleFor(x => x.HomeScore)
                .NotNull()
                .WithMessage("Укажите счет хозяев.")
                .GreaterThanOrEqualTo(0)
                .WithMessage("Счет не может быть отрицательным.");

            RuleFor(x => x.AwayScore)
                .NotNull()
                .WithMessage("Укажите счет гостей.")
                .GreaterThanOrEqualTo(0)
                .WithMessage("Счет не может быть отрицательным.");
        });
    }
}
