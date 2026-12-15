using System.ComponentModel.DataAnnotations;

namespace TournamentApp.Models;

public class Team
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Название команды обязательно")]
    [StringLength(100, ErrorMessage = "Название команды не может быть длиннее 100 символов")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Укажите количество звёзд")]
    [Range(0.5, 5.0, ErrorMessage = "Количество звёзд должно быть от 0.5 до 5.0")]
    public decimal Stars { get; set; } = 3.0m;

    [Required(ErrorMessage = "Выберите лигу")]
    public int LeagueId { get; set; }

    public League? League { get; set; }
}
