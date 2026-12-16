using TournamentApp.Domain.Common;
using TournamentApp.Domain.Enums;

namespace TournamentApp.Domain.Models;

public class League
{
    public const int MAX_NAME_LENGTH = 100;

    private League(
        int id,
        string name,
        Country country,
        TeamGender gender)
    {
        Id = id;
        Name = name;
        Country = country;
        Gender = gender;
    }

#pragma warning disable CS8618 
    private League() { }
#pragma warning restore CS8618 

    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public Country Country { get; set; }
    public TeamGender Gender { get; set; }

    public static Result<League> Create(int id, string name, Country country, TeamGender teamGender)
    {
        var errors = new List<DomainError>();

        DomainValidators.ValidateName(name, errors, MAX_NAME_LENGTH);

        return errors.Count > 0
            ? Result<League>.Failure(errors)
            : Result<League>.Success(new League(id, name.Trim(), country, teamGender));
    }

    public ICollection<Team> Teams { get; set; } = new List<Team>();
}
