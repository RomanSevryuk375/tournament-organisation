using System.Text.RegularExpressions;
using TournamentApp.Domain.Common;
using TournamentApp.Domain.Models.Tournaments;

namespace TournamentApp.Domain.Models;

public sealed partial class Participant
{
    public const int MAX_NAME_LENGTH = 50;
    public const int MAX_EMAIL_LENGTH = 100;
    public const int MAX_PHONE_LENGTH = 20;
    private const string PHONE_REGEX = @"^\+375\s?\(?\d{2}\)?\s?\d{3}-?\d{2}-?\d{2}$";
    private const string EMAIL_REGEX = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

    private Participant(
        string name,
        string? email,
        string? phone)
    {
        Name = name;
        Email = email;
        Phone = phone;
        CreatedAt = DateTime.Now;
    }

#pragma warning disable CS8618 
    private Participant() { }
#pragma warning restore CS8618 

    private readonly List<TournamentParticipant> _tournamentParticipants = [];
    private readonly List<Match> _homeMatches = [];
    private readonly List<Match> _awayMatches = [];

    public int Id { get; private set; }
    public string Name { get; private set; }
    public string? Email { get; private set; }
    public string? Phone { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public IReadOnlyCollection<TournamentParticipant> TournamentParticipants =>
        _tournamentParticipants.AsReadOnly();
    public IReadOnlyCollection<Match> HomeMatches => _homeMatches.AsReadOnly();
    public IReadOnlyCollection<Match> AwayMatches => _awayMatches.AsReadOnly();

    public static Result<Participant> Create(
        string name,
        string? email = null,
        string? phone = null)
    {
        var errors = new List<DomainError>();

        ValidateSettings(name, email, phone, errors);

        return errors.Count > 0
            ? Result<Participant>.Failure(errors)
            : Result<Participant>.Success(new Participant(
                name.Trim(),
                email: string.IsNullOrWhiteSpace(email) ? null : email.Trim(),
                phone: string.IsNullOrWhiteSpace(phone) ? null : phone.Trim()));
    }

    public Result Update(
        string name,
        string? email = null,
        string? phone = null)
    {
        var errors = new List<DomainError>();

        ValidateSettings(name, email, phone, errors);

        if (errors.Count > 0)
        {
            return Result.Failure(errors);
        }

        Name = name.Trim();
        Email = string.IsNullOrWhiteSpace(email) ? null : email.Trim();
        Phone = string.IsNullOrWhiteSpace(phone) ? null : phone.Trim();

        return Result.Success();
    }

    private static void ValidateSettings(string name, string? email, string? phone, List<DomainError> errors)
    {
        DomainValidators.ValidateName(
            name, errors, MAX_NAME_LENGTH,
            nameof(Name), displayName: "Имя участника",
            isRequired: true);

        if (!string.IsNullOrWhiteSpace(email))
        {
            var trimmedEmail = email.Trim();
            if (trimmedEmail.Length > MAX_EMAIL_LENGTH)
            {
                errors.Add(new(nameof(Email), $"Email не должен превышать {MAX_EMAIL_LENGTH} символов."));
            }
            else if (!EmailRegex().IsMatch(trimmedEmail))
            {
                errors.Add(new(nameof(Email), "Некорректный формат email."));
            }
        }

        if (!string.IsNullOrWhiteSpace(phone))
        {
            var trimmedPhone = phone.Trim();
            if (trimmedPhone.Length > MAX_PHONE_LENGTH)
            {
                errors.Add(new(nameof(Phone), $"Телефон не должен превышать {MAX_PHONE_LENGTH} символов."));
            }
            else if (!PhoneRegex().IsMatch(trimmedPhone))
            {
                errors.Add(new(nameof(Phone), "Телефон должен соответствовать формату +375 (XX) XXX-XX-XX."));
            }
        }
    }

    [GeneratedRegex(EMAIL_REGEX)]
    private static partial Regex EmailRegex();
    [GeneratedRegex(PHONE_REGEX)]
    private static partial Regex PhoneRegex();
}
