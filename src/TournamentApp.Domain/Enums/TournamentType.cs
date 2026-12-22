using System.ComponentModel.DataAnnotations;

namespace TournamentApp.Domain.Enums;

public enum TournamentType
{
    [Display(Name = "5 на 5")]
    FiveVsFive,

    [Display(Name = "5 на 5 с большими")]
    FiveVsFiveBig,

    [Display(Name = "11 на 11")]
    ElevenVsEleven
}
