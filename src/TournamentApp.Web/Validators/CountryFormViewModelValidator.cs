using FluentValidation;
using TournamentApp.Domain.Models;
using TournamentApp.Web.ViewModels.Teams;

namespace TournamentApp.Web.Validators;

public sealed class CountryFormViewModelValidator :
    AbstractValidator<CountryFormViewModel>
{
    public CountryFormViewModelValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Название страны обязательно.")
            .Must(name => name.Trim().Length <= Country.MAX_NAME_LENGTH)
            .When(x => !string.IsNullOrWhiteSpace(x.Name))
            .WithMessage($"Название страны не может превышать {Country.MAX_NAME_LENGTH} символов.");

        RuleFor(x => x.Gender)
            .IsInEnum()
            .WithMessage("Некорректный пол категории.");
    }
}
