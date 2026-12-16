using System.ComponentModel.DataAnnotations;

namespace TournamentApp.Domain.Enums;

public enum TeamGender
{
    [Display(Name = "Мужчины")]
    Men,

    [Display(Name = "Женщины")]
    Women
}
