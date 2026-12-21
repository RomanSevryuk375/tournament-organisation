using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using TournamentApp.Application.Interfaces;
using TournamentApp.Web.Extensions;
using TournamentApp.Web.ViewModels.Participants;

namespace TournamentApp.Web.Controllers;

public class ParticipantsController(
    IParticipantService participantService,
    IValidator<ParticipantFormViewModel> validator) : Controller
{
    private readonly IParticipantService _participantService = participantService;
    private readonly IValidator<ParticipantFormViewModel> _validator = validator;

    public async Task<IActionResult> Index(
        CancellationToken cancellationToken = default)
    {
        var participants = await _participantService.GetAllParticipantsAsync(cancellationToken);
        return View(participants);
    }

    public IActionResult Create() => View(new ParticipantFormViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        ParticipantFormViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (!await ModelState.ValidateAsync(_validator, model, cancellationToken))
        {
            return View(model);
        }

        var result = await _participantService.CreateParticipantAsync(
            model.ToCreateRequest(),
            cancellationToken);

        if (result.IsFailure)
        {
            ModelState.AddDomainErrors(result.Errors);
            return View(model);
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(
        int id,
        CancellationToken cancellationToken = default)
    {
        var result = await _participantService.GetParticipantByIdAsync(id, cancellationToken);
        if (result.IsFailure)
        {
            return NotFound();
        }

        var participant = result.Value;
        return View(new ParticipantFormViewModel
        {
            Id = participant.Id,
            Name = participant.Name,
            Email = participant.Email,
            Phone = participant.Phone
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        ParticipantFormViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (model.Id.HasValue && model.Id.Value != id)
        {
            return BadRequest();
        }

        model.Id = id;

        if (!await ModelState.ValidateAsync(_validator, model, cancellationToken))
        {
            return View(model);
        }

        var result = await _participantService.UpdateParticipantAsync(
            model.ToUpdateRequest(id),
            cancellationToken);

        if (result.IsFailure)
        {
            ModelState.AddDomainErrors(result.Errors);
            return View(model);
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken = default)
    {
        var result = await _participantService.GetParticipantByIdAsync(id, cancellationToken);
        return result.IsFailure ? NotFound() : View(result.Value);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(
        int id,
        CancellationToken cancellationToken = default)
    {
        var result = await _participantService.DeleteParticipantAsync(id, cancellationToken);
        if (result.IsFailure)
        {
            TempData["Error"] = result.ToErrorMessage();
        }

        return RedirectToAction(nameof(Index));
    }
}
