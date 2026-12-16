using TournamentApp.Domain.Common;

namespace TournamentApp.Domain.Models;

public sealed class Team
{
    private const decimal MIN_GRADATION = 0.5m;
    private const decimal MAX_STARS_COUNT = 5.0m;
    private const decimal MIN_STARS_COUNT = 0.5m;
    private const int MAX_NAME_LENGTH = 100;

    private Team(
        int id,
        string name,
        decimal stars,
        League league)
    {
        Id = id;
        Name = name;
        Stars = stars;
        League = league;
    }

#pragma warning disable CS8618 
    private Team() { }
#pragma warning restore CS8618 

    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Stars { get; set; } = 3.0m;
    public League League { get; set; }

    public static Result<Team> Create(int id, string name, decimal stars, League league)
    {
        var errors = new List<DomainError>();

        DomainValidators.ValidateName(name, errors, MAX_NAME_LENGTH);
        ValidateStars(stars, errors);

        return errors.Count > 0
            ? Result<Team>.Failure(errors)
            : Result<Team>.Success(new Team(id, name.Trim(), stars, league));
    }

    public Result Update(string name, decimal stars, League league)
    {
        var errors = new List<DomainError>();

        DomainValidators.ValidateName(name, errors, MAX_NAME_LENGTH);
        ValidateStars(stars, errors);

        Name = name;
        Stars = stars;
        League = league;

        return Result.Success();
    }

    private static void ValidateStars(decimal stars, List<DomainError> errors)
    {
        if (stars < MIN_STARS_COUNT ||
            stars > MAX_STARS_COUNT ||
            stars % MIN_GRADATION != 0)
        {
            errors.Add(new(nameof(Stars),
                $"Количество звёзд должно быть от {MIN_STARS_COUNT} " +
                $"до {MAX_STARS_COUNT} с шагом {MIN_STARS_COUNT}"));
        }
    }
}
