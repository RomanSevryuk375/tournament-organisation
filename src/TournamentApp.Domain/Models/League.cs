using TournamentApp.Domain.Common;
using TournamentApp.Domain.Enums;

namespace TournamentApp.Domain.Models;

public sealed class League
{
    public const int MAX_NAME_LENGTH = 100;

    private League(
        string name,
        int countryId,
        TeamGender gender)
    {
        Name = name;
        CountryId = countryId;
        Gender = gender;
    }

#pragma warning disable CS8618 
    private League() { }
#pragma warning restore CS8618 

    private readonly List<Team> _teams = [];

    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public int CountryId { get; private set; }
    public TeamGender Gender { get; private set; }

    public Country Country { get; private set; } = null!;
    public IReadOnlyCollection<Team> Teams => _teams.AsReadOnly();

    public static Result<League> Create(string name, int countryId, TeamGender teamGender)
    {
        var errors = new List<DomainError>();

        ValidateSettings(name, countryId, teamGender, errors);

        return errors.Count > 0
            ? Result<League>.Failure(errors)
            : Result<League>.Success(new League(name.Trim(), countryId, teamGender));
    }

    public Result Update(string name, int countryId, TeamGender teamGender)
    {
        var errors = new List<DomainError>();

        ValidateSettings(name, countryId, teamGender, errors);

        if (errors.Count > 0)
        {
            return Result.Failure(errors);
        }

        Name = name.Trim();
        CountryId = countryId;
        Gender = teamGender;

        return Result.Success();
    }

    private static void ValidateSettings(
        string name,
        int countryId,
        TeamGender teamGender,
        List<DomainError> errors)
    {
        DomainValidators.ValidateName(
            name, errors, MAX_NAME_LENGTH,
            nameof(Name), displayName: "Название лиги",
            isRequired: true);

        DomainValidators.ValidateEnum(
            teamGender, errors,
            nameof(Gender), "Выбран неверный пол лиги.");

        DomainValidators.ValidateId(
            countryId, errors,
            nameof(CountryId), "Выбрана неверная страна.");
    }
}
