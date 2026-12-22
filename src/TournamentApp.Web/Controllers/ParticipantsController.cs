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

    public IActionResult Create()
    {
        var model = new ParticipantFormViewModel();
        return Request.IsModalRequest()
            ? PartialView("_ParticipantFormModal", model)
            : View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        ParticipantFormViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (!await ModelState.ValidateAsync(_validator, model, cancellationToken))
        {
            return FormFailureResult(model);
        }

        var result = await _participantService.CreateParticipantAsync(
            model.ToCreateRequest(),
            cancellationToken);

        if (result.IsFailure)
        {
            ModelState.AddDomainErrors(result.Errors);
            return FormFailureResult(model);
        }

        TempData["Success"] = $"Участник «{result.Value.Name}» добавлен.";
        return SuccessResult(nameof(Index));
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
        var model = new ParticipantFormViewModel
        {
            Id = participant.Id,
            Name = participant.Name,
            Email = participant.Email,
            Phone = participant.Phone
        };

        return Request.IsModalRequest()
            ? PartialView("_ParticipantFormModal", model)
            : View(model);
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
            return FormFailureResult(model);
        }

        var result = await _participantService.UpdateParticipantAsync(
            model.ToUpdateRequest(id),
            cancellationToken);

        if (result.IsFailure)
        {
            ModelState.AddDomainErrors(result.Errors);
            return FormFailureResult(model);
        }

        TempData["Success"] = $"Участник «{result.Value.Name}» обновлён.";
        return SuccessResult(nameof(Index));
    }

    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken = default)
    {
        var result = await _participantService.GetParticipantByIdAsync(id, cancellationToken);
        if (result.IsFailure)
        {
            return NotFound();
        }

        return Request.IsModalRequest()
            ? PartialView("_DeleteParticipantModal", result.Value)
            : View(result.Value);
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
        else
        {
            TempData["Success"] = $"Участник «{result.Value.Name}» удалён.";
        }

        return SuccessResult(nameof(Index));
    }

    private IActionResult FormFailureResult(ParticipantFormViewModel model)
    {
        if (Request.IsModalRequest())
        {
            Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
            return PartialView("_ParticipantFormModal", model);
        }

        return View(model.IsEdit ? nameof(Edit) : nameof(Create), model);
    }

    private IActionResult SuccessResult(string actionName) =>
        Request.IsModalRequest()
            ? Ok(new { redirectUrl = Url.Action(actionName) })
            : RedirectToAction(actionName);
}
