using FluentValidation;
using System.Text.RegularExpressions;
using TournamentApp.Domain.Models;
using TournamentApp.Web.ViewModels.Participants;

namespace TournamentApp.Web.Validators;

public sealed partial class ParticipantFormViewModelValidator :
    AbstractValidator<ParticipantFormViewModel>
{
    public ParticipantFormViewModelValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Имя участника обязательно.")
            .Must(name => name.Trim().Length <= Participant.MAX_NAME_LENGTH)
            .When(x => !string.IsNullOrWhiteSpace(x.Name))
            .WithMessage($"Имя участника не может превышать {Participant.MAX_NAME_LENGTH} символов.");

        When(x => !string.IsNullOrWhiteSpace(x.Email), () =>
        {
            RuleFor(x => x.Email!)
                .Must(email => email.Trim().Length <= Participant.MAX_EMAIL_LENGTH)
                .WithMessage($"Email не может превышать {Participant.MAX_EMAIL_LENGTH} символов.")
                .Must(email => EmailRegex().IsMatch(email.Trim()))
                .WithMessage("Некорректный формат email.");
        });

        When(x => !string.IsNullOrWhiteSpace(x.Phone), () =>
        {
            RuleFor(x => x.Phone!)
                .Must(phone => phone.Trim().Length <= Participant.MAX_PHONE_LENGTH)
                .WithMessage($"Телефон не может превышать {Participant.MAX_PHONE_LENGTH} символов.")
                .Must(phone => PhoneRegex().IsMatch(phone.Trim()))
                .WithMessage("Телефон должен быть в белорусском формате (+375 XX XXX-XX-XX).");
        });
    }

    [GeneratedRegex(Participant.EMAIL_REGEX)]
    private static partial Regex EmailRegex();

    [GeneratedRegex(Participant.PHONE_REGEX)]
    private static partial Regex PhoneRegex();
}
