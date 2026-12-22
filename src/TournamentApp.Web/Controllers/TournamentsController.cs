using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using TournamentApp.Application.Interfaces;
using TournamentApp.Domain.Common;
using TournamentApp.Domain.Enums;
using TournamentApp.Web.Extensions;
using TournamentApp.Web.ViewModels.Tournaments;

namespace TournamentApp.Web.Controllers;

public class TournamentsController(
    ITournamentService tournamentService,
    IParticipantService participantService,
    IMatchService matchService,
    IStatisticsService statisticsService,
    ITeamService teamService,
    ILeagueService leagueService,
    IValidator<CreateTournamentViewModel> createValidator,
    IValidator<EditTournamentViewModel> editValidator) : Controller
{
    private readonly ITournamentService _tournamentService = tournamentService;
    private readonly IParticipantService _participantService = participantService;
    private readonly IMatchService _matchService = matchService;
    private readonly IStatisticsService _statisticsService = statisticsService;
    private readonly ITeamService _teamService = teamService;
    private readonly ILeagueService _leagueService = leagueService;
    private readonly IValidator<CreateTournamentViewModel> _createValidator = createValidator;
    private readonly IValidator<EditTournamentViewModel> _editValidator = editValidator;

    public async Task<IActionResult> Index(
        List<int>? participantCounts,
        int? participantCount,
        List<int>? participantIds,
        TournamentType? type,
        TeamGender? gender,
        CancellationToken cancellationToken = default)
    {
        var counts = (participantCounts ?? []).AsEnumerable();
        if (participantCount is > 0)
        {
            counts = counts.Append(participantCount.Value);
        }

        var model = new TournamentIndexViewModel
        {
            SelectedParticipantCounts = counts.Where(c => c > 0).Distinct().OrderBy(c => c).ToList(),
            SelectedParticipantIds = participantIds?.Where(id => id > 0).Distinct().ToList() ?? [],
            SelectedType = type.HasValue && Enum.IsDefined(type.Value) ? type : null,
            SelectedGender = gender.HasValue && Enum.IsDefined(gender.Value) ? gender : null
        };

        model.Tournaments = await _tournamentService.GetAllTournamentsAsync(
            model.ToFilterRequest(),
            cancellationToken);
        model.Participants = await _participantService.GetAllParticipantsAsync(cancellationToken);

        return View(model);
    }

    public Task<IActionResult> Create(CancellationToken cancellationToken = default) =>
        CreateViewAsync(new CreateTournamentViewModel(), cancellationToken);

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        CreateTournamentViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (!await ModelState.ValidateAsync(_createValidator, model, cancellationToken))
        {
            return await CreateViewAsync(model, cancellationToken, isFailure: true);
        }

        var result = await _tournamentService.CreateTournamentAsync(model.ToCreateRequest(), cancellationToken);
        if (result.IsFailure)
        {
            ModelState.AddDomainErrors(result.Errors);
            return await CreateViewAsync(model, cancellationToken, isFailure: true);
        }

        TempData["Success"] = "Турнир успешно создан!";
        return Request.IsModalRequest()
            ? Ok(new { redirectUrl = Url.Action(nameof(Index)) })
            : RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Standings(
        int id,
        CancellationToken cancellationToken = default)
    {
        var tournamentResult = await _tournamentService.GetTournamentByIdAsync(id, cancellationToken);
        if (tournamentResult.IsFailure)
        {
            return NotFound();
        }

        var standingsResult = await _statisticsService.GetTournamentStandingsAsync(id, cancellationToken);
        if (standingsResult.IsFailure)
        {
            return NotFound();
        }

        return View(new TournamentStandingsViewModel
        {
            Tournament = tournamentResult.Value,
            Standings = standingsResult.Value
        });
    }

    public async Task<IActionResult> Matches(
        int id,
        CancellationToken cancellationToken = default)
    {
        var tournamentResult = await _tournamentService.GetTournamentByIdAsync(id, cancellationToken);
        if (tournamentResult.IsFailure)
        {
            return NotFound();
        }

        return View(new TournamentMatchesViewModel
        {
            Tournament = tournamentResult.Value,
            Matches = await _matchService.GetTournamentMatchesAsync(id, cancellationToken)
        });
    }

    public async Task<IActionResult> Edit(
        int id,
        string? returnUrl = null,
        CancellationToken cancellationToken = default)
    {
        var result = await _tournamentService.GetTournamentByIdAsync(id, cancellationToken);
        if (result.IsFailure)
        {
            return NotFound();
        }

        var model = EditTournamentViewModel.FromTournament(
            result.Value,
            ResolveSafeReturnUrl(returnUrl));

        model.Teams = await _teamService.GetAllTeamsWithLeagueAsync(cancellationToken);
        model.Leagues = await _leagueService.GetAllLeaguesWithCountryAsync(cancellationToken);

        return Request.IsModalRequest()
            ? PartialView("_EditTournamentModal", model)
            : View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        EditTournamentViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (model.Id != 0 && model.Id != id)
        {
            return BadRequest();
        }

        model.Id = id;
        model.ReturnUrl = ResolveSafeReturnUrl(model.ReturnUrl);

        if (!await ModelState.ValidateAsync(_editValidator, model, cancellationToken))
        {
            return await EditViewAsync(model, id, cancellationToken, isFailure: true);
        }

        var result = await _tournamentService.UpdateTournamentAsync(model.ToUpdateRequest(id), cancellationToken);
        if (result.IsFailure)
        {
            ModelState.AddDomainErrors(result.Errors);
            return await EditViewAsync(model, id, cancellationToken, isFailure: true);
        }

        TempData["Success"] = "Настройки турнира обновлены.";
        var targetUrl = model.ReturnUrl ?? Url.Action(nameof(Index));
        if (Request.IsModalRequest())
        {
            return Ok(new { redirectUrl = targetUrl });
        }

        return model.ReturnUrl is not null
            ? LocalRedirect(model.ReturnUrl)
            : RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken = default)
    {
        var result = await _tournamentService.GetTournamentByIdAsync(id, cancellationToken);
        if (result.IsFailure)
        {
            if (Request.IsModalRequest())
            {
                return NotFound();
            }

            TempData["Error"] = result.ToErrorMessage();
            return RedirectToAction(nameof(Index));
        }

        return Request.IsModalRequest()
            ? PartialView("_DeleteTournamentModal", result.Value)
            : View(result.Value);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(
        int id,
        CancellationToken cancellationToken = default)
    {
        var result = await _tournamentService.DeleteTournamentAsync(id, cancellationToken);
        if (result.IsFailure)
        {
            TempData["Error"] = result.ToErrorMessage();
        }
        else
        {
            TempData["Success"] = "Турнир успешно удален!";
        }

        return Request.IsModalRequest()
            ? Ok(new { redirectUrl = Url.Action(nameof(Index)) })
            : RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> GeneratePlayoff(int id, CancellationToken cancellationToken = default) =>
        ExecuteMatchActionAsync(id, () => _matchService.GeneratePlayoffAsync(id, cancellationToken), "Плей-офф успешно сгенерирован!");

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> RegeneratePlayoff(int id, CancellationToken cancellationToken = default) =>
        ExecuteMatchActionAsync(id, () => _matchService.RegeneratePlayoffAsync(id, cancellationToken), "Плей-офф успешно перегенерирован!");

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> GenerateFinal(int id, CancellationToken cancellationToken = default) =>
        ExecuteMatchActionAsync(id, () => _matchService.GenerateFinalAsync(id, cancellationToken), "Финальный матч успешно создан!");

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> GenerateRandomGroupResults(int id, CancellationToken cancellationToken = default) =>
        ExecuteMatchActionAsync(id, () => _matchService.GenerateRandomGroupResultsAsync(id, cancellationToken), "Случайные результаты для групповых матчей успешно сгенерированы!");

    private async Task<IActionResult> ExecuteMatchActionAsync(
        int id,
        Func<Task<Result>> action,
        string successMessage)
    {
        var result = await action();
        if (result.IsFailure)
        {
            TempData["Error"] = result.ToErrorMessage();
        }
        else
        {
            TempData["Success"] = successMessage;
        }

        return RedirectToAction(nameof(Matches), new { id });
    }

    private async Task<IActionResult> CreateViewAsync(
        CreateTournamentViewModel model,
        CancellationToken cancellationToken,
        bool isFailure = false)
    {
        model.AvailableParticipants = await _participantService.GetAllParticipantsAsync(cancellationToken);
        model.Teams = await _teamService.GetAllTeamsWithLeagueAsync(cancellationToken);
        model.Leagues = await _leagueService.GetAllLeaguesWithCountryAsync(cancellationToken);

        if (Request.IsModalRequest())
        {
            if (isFailure)
            {
                Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
            }

            return PartialView("_CreateTournamentModal", model);
        }

        return View(model);
    }

    private async Task<IActionResult> EditViewAsync(
        EditTournamentViewModel model,
        int id,
        CancellationToken cancellationToken,
        bool isFailure = false)
    {
        var result = await _tournamentService.GetTournamentByIdAsync(id, cancellationToken);
        if (result.IsFailure)
        {
            return NotFound();
        }

        var tournament = result.Value;
        model.HasStarted = tournament.HasStarted;
        model.PlayoffGenerated = tournament.PlayoffGenerated;
        model.IsCompleted = tournament.IsCompleted;

        var participantNames = tournament.TournamentParticipants
            .ToDictionary(tp => tp.ParticipantId, tp => tp.Participant.Name);

        foreach (var participant in model.Participants)
        {
            if (participantNames.TryGetValue(participant.ParticipantId, out var name))
            {
                participant.ParticipantName = name;
            }
        }

        model.Teams = await _teamService.GetAllTeamsWithLeagueAsync(cancellationToken);
        model.Leagues = await _leagueService.GetAllLeaguesWithCountryAsync(cancellationToken);

        if (Request.IsModalRequest())
        {
            if (isFailure)
            {
                Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
            }

            return PartialView("_EditTournamentModal", model);
        }

        return View(model);
    }

    private string? ResolveSafeReturnUrl(string? returnUrl)
    {
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return returnUrl;
        }

        var referer = Request.Headers.Referer.ToString();
        if (Uri.TryCreate(referer, UriKind.Absolute, out var refererUri) &&
            string.Equals(refererUri.Host, Request.Host.Host, StringComparison.OrdinalIgnoreCase) &&
            Url.IsLocalUrl(refererUri.PathAndQuery) &&
            refererUri.AbsolutePath.StartsWith("/Tournaments", StringComparison.OrdinalIgnoreCase) &&
            !refererUri.AbsolutePath.StartsWith("/Tournaments/Edit", StringComparison.OrdinalIgnoreCase))
        {
            return refererUri.PathAndQuery;
        }

        return null;
    }
}
