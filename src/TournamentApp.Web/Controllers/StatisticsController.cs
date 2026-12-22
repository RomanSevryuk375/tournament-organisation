using Microsoft.AspNetCore.Mvc;
using TournamentApp.Application.Interfaces;
using TournamentApp.Web.ViewModels.Statistics;

namespace TournamentApp.Web.Controllers;

public class StatisticsController(
    IParticipantService participantService,
    IStatisticsService statisticsService) : Controller
{
    private readonly IParticipantService _participantService = participantService;
    private readonly IStatisticsService _statisticsService = statisticsService;

    public async Task<IActionResult> Index(
        CancellationToken cancellationToken = default)
    {
        return View(new StatisticsIndexViewModel
        {
            ParticipantStatistics = await _statisticsService.GetAllParticipantsStatisticsAsync(cancellationToken),
            HeadToHeadStatistics = await _statisticsService.GetHeadToHeadStatisticsAsync(cancellationToken: cancellationToken),
            Records = await _statisticsService.GetRecordsStatisticsAsync(cancellationToken: cancellationToken)
        });
    }

    public async Task<IActionResult> Participant(
        int id,
        CancellationToken cancellationToken = default)
    {
        var participantResult = await _participantService.GetParticipantByIdAsync(id, cancellationToken);
        if (participantResult.IsFailure)
        {
            return NotFound();
        }

        var statsResult = await _statisticsService.GetParticipantStatisticsAsync(id, cancellationToken);
        if (statsResult.IsFailure)
        {
            return NotFound();
        }

        ViewBag.Participant = participantResult.Value;
        return View(statsResult.Value);
    }
}
