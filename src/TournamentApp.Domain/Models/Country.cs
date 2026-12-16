using System.ComponentModel.DataAnnotations;

namespace TournamentApp.Domain.Models;

public class Country
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Название страны обязательно")]
    [StringLength(100, ErrorMessage = "Название страны не может быть длиннее 100 символов")]
    public string Name { get; set; } = string.Empty;

    public ICollection<League> Leagues { get; set; } = new List<League>();
}
