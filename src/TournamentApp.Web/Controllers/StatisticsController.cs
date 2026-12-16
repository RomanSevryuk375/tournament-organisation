using Microsoft.AspNetCore.Mvc;
using TournamentApp.Application.Interfaces;
using TournamentApp.Domain.Models;

namespace TournamentApp.Web.Controllers;

public class StatisticsController(
    IParticipantService participantService,
    IStatisticsService statisticsService) : Controller
{
    private readonly IParticipantService _participantService = participantService;
    private readonly IStatisticsService _statisticsService = statisticsService;

    public async Task<IActionResult> Index()
    {
        var participants = await _participantService.GetAllParticipantsAsync();
        var participantStats = new List<ParticipantStatistics>();

        foreach (var participant in participants)
        {
            var stats = await _statisticsService.GetParticipantStatisticsAsync(participant.Id);
            participantStats.Add(stats);
        }

        ViewBag.ParticipantStatistics = participantStats;

        var headToHeadStats = await _statisticsService.GetHeadToHeadStatisticsAsync();
        ViewBag.HeadToHeadStatistics = headToHeadStats;

        return View();
    }

    public async Task<IActionResult> Participant(int id)
    {
        var stats = await _statisticsService.GetParticipantStatisticsAsync(id);
        var participant = await _participantService.GetParticipantByIdAsync(id);

        if (participant == null)
        {
            return NotFound();
        }

        ViewBag.Participant = participant;
        return View(stats);
    }

    public async Task<IActionResult> HeadToHead()
    {
        var headToHeadStats = await _statisticsService.GetHeadToHeadStatisticsAsync();
        return View(headToHeadStats);
    }
}
