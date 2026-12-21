using FluentValidation;
using System.Globalization;
using TournamentApp.Domain.Models;
using TournamentApp.Web.ViewModels.Teams;

namespace TournamentApp.Web.Validators;

public sealed class TeamFormViewModelValidator :
    AbstractValidator<TeamFormViewModel>
{
    public TeamFormViewModelValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Название команды обязательно.")
            .Must(name => name.Trim().Length <= Team.MAX_NAME_LENGTH)
            .When(x => !string.IsNullOrWhiteSpace(x.Name))
            .WithMessage($"Название команды не может превышать {Team.MAX_NAME_LENGTH} символов.");

        RuleFor(x => x.LeagueId)
            .GreaterThan(0)
            .WithMessage("Выберите лигу.");

        RuleFor(x => x.Stars)
            .NotEmpty()
            .WithMessage("Укажите рейтинг команды.")
            .Must(IsValidStars)
            .When(x => !string.IsNullOrWhiteSpace(x.Stars))
            .WithMessage(
                $"Рейтинг команды должен быть числом от {Team.MIN_STARS_COUNT:0.0} до {Team.MAX_STARS_COUNT:0.0} с шагом {Team.MIN_GRADATION:0.0}.");

        RuleFor(x => x.Gender)
            .IsInEnum()
            .WithMessage("Некорректный пол категории.");
    }

    private static bool IsValidStars(string stars)
    {
        if (!decimal.TryParse(
                stars.Trim().Replace(',', '.'),
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out var value))
        {
            return false;
        }

        return value >= Team.MIN_STARS_COUNT
               && value <= Team.MAX_STARS_COUNT
               && value % Team.MIN_GRADATION == 0;
    }
}
