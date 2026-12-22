using TournamentApp.Domain.Common;

namespace TournamentApp.Domain.Models;

public sealed class Team
{
    public const decimal MIN_GRADATION = 0.5m;
    public const decimal MAX_STARS_COUNT = 5.0m;
    public const decimal MIN_STARS_COUNT = 0.5m;
    public const int MAX_NAME_LENGTH = 100;

    private Team(
        string name,
        decimal stars,
        int leagueId)
    {
        Name = name;
        Stars = stars;
        LeagueId = leagueId;
    }

#pragma warning disable CS8618 
    private Team() { }
#pragma warning restore CS8618 

    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public decimal Stars { get; private set; } = 3.0m;
    public int LeagueId { get; private set; }

    public League League { get; private set; } = null!;

    public static Result<Team> Create(string name, decimal stars, int leagueId)
    {
        var errors = new List<DomainError>();

        ValidateSettings(name, stars, leagueId, errors);

        return errors.Count > 0
            ? Result<Team>.Failure(errors)
            : Result<Team>.Success(new Team(name.Trim(), stars, leagueId));
    }

    public Result Update(string name, decimal stars, int leagueId)
    {
        var errors = new List<DomainError>();

        ValidateSettings(name, stars, leagueId, errors);

        if (errors.Count > 0)
        {
            return Result.Failure(errors);
        }

        Name = name.Trim();
        Stars = stars;
        LeagueId = leagueId;

        return Result.Success();
    }

    private static void ValidateSettings(
        string name,
        decimal stars,
        int leagueId,
        List<DomainError> errors)
    {
        DomainValidators.ValidateName(
            name, errors, MAX_NAME_LENGTH,
            nameof(Name), displayName: "Название команды",
            isRequired: true);

        ValidateStars(stars, errors);

        DomainValidators.ValidateId(
            leagueId, errors,
            nameof(LeagueId), "Выбрана неверная лига.");
    }

    private static void ValidateStars(decimal stars, List<DomainError> errors)
    {
        if (stars < MIN_STARS_COUNT ||
            stars > MAX_STARS_COUNT ||
            stars % MIN_GRADATION != 0)
        {
            errors.Add(new(nameof(Stars),
                $"Количество звёзд должно быть от {MIN_STARS_COUNT} " +
                $"до {MAX_STARS_COUNT} с шагом {MIN_GRADATION}"));
        }
    }
}
