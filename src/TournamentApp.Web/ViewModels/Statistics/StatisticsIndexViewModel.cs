using TournamentApp.Application.DTOs;

namespace TournamentApp.Web.ViewModels.Statistics;

public sealed class StatisticsIndexViewModel
{
    public List<ParticipantStatistics> ParticipantStatistics { get; set; } = [];
    public List<HeadToHeadStatistics> HeadToHeadStatistics { get; set; } = [];
    public RecordsStatistics Records { get; set; } = new();
}
