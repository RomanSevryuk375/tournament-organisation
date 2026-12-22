using TournamentApp.Domain.Common;

namespace TournamentApp.Domain.Models;

public sealed class Country
{
    public const int MAX_NAME_LENGTH = 100;

    private Country(string name)
    {
        Name = name;
    }

    private Country() { }

    private readonly List<League> _leagues = [];

    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;

    public IReadOnlyCollection<League> Leagues => _leagues.AsReadOnly();

    public static Result<Country> Create(string name)
    {
        var errors = new List<DomainError>(1);

        ValidateSettings(name, errors);

        return errors.Count > 0
            ? Result<Country>.Failure(errors)
            : Result<Country>.Success(new Country(name.Trim()));
    }

    public Result Update(string name)
    {
        var errors = new List<DomainError>(1);

        ValidateSettings(name, errors);

        if (errors.Count > 0)
        {
            return Result.Failure(errors);
        }

        Name = name.Trim();

        return Result.Success();
    }

    private static void ValidateSettings(string name, List<DomainError> errors)
    {
        DomainValidators.ValidateName(
            name, errors, MAX_NAME_LENGTH,
            nameof(Name), displayName: "Название страны",
            isRequired: true);
    }
}
