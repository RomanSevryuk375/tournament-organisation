using FluentValidation;
using TournamentApp.Domain.Models;
using TournamentApp.Web.ViewModels.Teams;

namespace TournamentApp.Web.Validators;

public sealed class LeagueFormViewModelValidator :
    AbstractValidator<LeagueFormViewModel>
{
    public LeagueFormViewModelValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Название лиги обязательно.")
            .Must(name => name.Trim().Length <= League.MAX_NAME_LENGTH)
            .When(x => !string.IsNullOrWhiteSpace(x.Name))
            .WithMessage($"Название лиги не может превышать {League.MAX_NAME_LENGTH} символов.");

        RuleFor(x => x.CountryId)
            .GreaterThan(0)
            .WithMessage("Выберите страну.");

        RuleFor(x => x.Gender)
            .IsInEnum()
            .WithMessage("Некорректный пол категории.");
    }
}
