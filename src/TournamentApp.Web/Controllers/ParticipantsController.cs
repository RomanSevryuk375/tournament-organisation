using Microsoft.AspNetCore.Mvc;
using TournamentApp.Application.Interfaces;
using TournamentApp.Domain.Models;

namespace TournamentApp.Web.Controllers;

public class ParticipantsController(
    IParticipantService participantService,
    IStatisticsService statisticsService) : Controller
{
    private readonly IParticipantService _participantService = participantService;
    private readonly IStatisticsService _statisticsService = statisticsService;

    public async Task<IActionResult> Index()
    {
        var participants = await _participantService.GetAllParticipantsAsync();
        return View(participants);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Participant participant)
    {
        if (ModelState.IsValid)
        {
            await ValidateUniquenessAsync(participant);
        }

        if (ModelState.IsValid)
        {
            await _participantService.CreateParticipantAsync(participant);
            return RedirectToAction(nameof(Index));
        }
        return View(participant);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var participant = await _participantService.GetParticipantByIdAsync(id);
        if (participant == null)
        {
            return NotFound();
        }
        return View(participant);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Participant participant)
    {
        if (id != participant.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            await ValidateUniquenessAsync(participant, id);
        }

        if (ModelState.IsValid)
        {
            var success = await _participantService.UpdateParticipantAsync(id, participant);
            if (success)
            {
                return RedirectToAction(nameof(Index));
            }
            else
            {
                return NotFound();
            }
        }
        return View(participant);
    }

    public async Task<IActionResult> Delete(int id)
    {
        var participant = await _participantService.GetParticipantByIdAsync(id);
        if (participant == null)
        {
            return NotFound();
        }
        return View(participant);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var success = await _participantService.DeleteParticipantAsync(id);
        if (!success)
        {
            TempData["Error"] = "Невозможно удалить участника с завершенными матчами";
            return RedirectToAction(nameof(Index));
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Statistics(int id)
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

    private async Task ValidateUniquenessAsync(Participant participant, int? excludeParticipantId = null)
    {
        if (!string.IsNullOrWhiteSpace(participant.Email) &&
            await _participantService.IsEmailTakenAsync(participant.Email, excludeParticipantId))
        {
            ModelState.AddModelError(nameof(Participant.Email), "Участник с таким email уже существует");
        }

        if (!string.IsNullOrWhiteSpace(participant.Phone) &&
            await _participantService.IsPhoneTakenAsync(participant.Phone, excludeParticipantId))
        {
            ModelState.AddModelError(nameof(Participant.Phone), "Участник с таким номером телефона уже существует");
        }
    }
}