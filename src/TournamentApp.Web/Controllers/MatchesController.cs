using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using TournamentApp.Application.Interfaces;
using TournamentApp.Web.Extensions;
using TournamentApp.Web.ViewModels.Matches;
using Match = TournamentApp.Domain.Models.Match;

namespace TournamentApp.Web.Controllers;

public class MatchesController(
    IMatchService matchService,
    IValidator<EditMatchResultViewModel> validator) : Controller
{
    private readonly IMatchService _matchService = matchService;
    private readonly IValidator<EditMatchResultViewModel> _validator = validator;

    public async Task<IActionResult> Edit(
        int id,
        CancellationToken cancellationToken = default)
    {
        var result = await _matchService.GetMatchByIdAsync(id, cancellationToken);
        if (result.IsFailure)
        {
            return NotFound();
        }

        var match = result.Value;
        var model = new EditMatchResultViewModel
        {
            MatchId = match.Id,
            HomeScore = match.HomeScore ?? 0,
            AwayScore = match.AwayScore ?? 0,
            IsCompleted = match.IsCompleted
        };

        ApplyDisplayFields(model, match);
        return Request.IsModalRequest()
            ? PartialView("_EditMatchModal", model)
            : View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        EditMatchResultViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (model.MatchId != 0 && model.MatchId != id)
        {
            return BadRequest();
        }

        model.MatchId = id;

        if (!await ModelState.ValidateAsync(_validator, model, cancellationToken))
        {
            return await EditViewAsync(model, id, cancellationToken, isFailure: true);
        }

        var result = await _matchService.UpdateMatchResultAsync(model.ToRequest(), cancellationToken);
        if (result.IsFailure)
        {
            ModelState.AddDomainErrors(result.Errors);
            return await EditViewAsync(model, id, cancellationToken, isFailure: true);
        }

        var tournamentId = model.TournamentId;
        if (tournamentId <= 0)
        {
            var matchResult = await _matchService.GetMatchByIdAsync(id, cancellationToken);
            if (matchResult.IsSuccess)
            {
                tournamentId = matchResult.Value.TournamentId;
            }
        }

        TempData["Success"] = "Результат матча сохранён.";
        var targetUrl = tournamentId > 0
            ? Url.Action("Matches", "Tournaments", new { id = tournamentId })
            : Url.Action("Index", "Tournaments");

        if (Request.IsModalRequest())
        {
            return Ok(new { redirectUrl = targetUrl });
        }

        return tournamentId > 0
            ? RedirectToAction("Matches", "Tournaments", new { id = tournamentId })
            : RedirectToAction("Index", "Tournaments");
    }

    private async Task<IActionResult> EditViewAsync(
        EditMatchResultViewModel model,
        int matchId,
        CancellationToken cancellationToken,
        bool isFailure = false)
    {
        var result = await _matchService.GetMatchByIdAsync(matchId, cancellationToken);
        if (result.IsFailure)
        {
            return NotFound();
        }

        ApplyDisplayFields(model, result.Value);

        if (Request.IsModalRequest())
        {
            if (isFailure)
            {
                Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
            }

            return PartialView("_EditMatchModal", model);
        }

        return View(model);
    }

    private static void ApplyDisplayFields(EditMatchResultViewModel model, Match match)
    {
        model.TournamentId = match.TournamentId;
        model.TournamentName = match.Tournament.Name;
        model.HomeParticipantName = match.HomeParticipant.Name;
        model.AwayParticipantName = match.AwayParticipant.Name;
        model.HomeTeamName = match.Tournament.TournamentParticipants
            .FirstOrDefault(tp => tp.ParticipantId == match.HomeParticipantId)?.TeamName;
        model.AwayTeamName = match.Tournament.TournamentParticipants
            .FirstOrDefault(tp => tp.ParticipantId == match.AwayParticipantId)?.TeamName;
        model.MatchType = match.Type;
    }
}
