using System.ComponentModel.DataAnnotations;

namespace TournamentApp.Models;

public class League
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Название лиги обязательно")]
    [StringLength(100, ErrorMessage = "Название лиги не может быть длиннее 100 символов")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Выберите страну")]
    public int CountryId { get; set; }

    public Country? Country { get; set; }

    [Required(ErrorMessage = "Выберите категорию")]
    public Tournament.TeamGender Gender { get; set; }

    public ICollection<Team> Teams { get; set; } = new List<Team>();
}
