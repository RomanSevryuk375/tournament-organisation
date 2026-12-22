using System.Globalization;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TournamentApp.Application.Interfaces;
using TournamentApp.Application.Services;
using TournamentApp.Domain.Enums;
using TournamentApp.Web.Extensions;
using TournamentApp.Web.ViewModels.Teams;

namespace TournamentApp.Web.Controllers;

public class TeamsController(
    ITeamService teamService,
    ICountryService countryService,
    ILeagueService leagueService,
    IValidator<CountryFormViewModel> countryValidator,
    IValidator<LeagueFormViewModel> leagueValidator,
    IValidator<TeamFormViewModel> teamValidator) : Controller
{
    private readonly ITeamService _teamService = teamService;
    private readonly ICountryService _countryService = countryService;
    private readonly ILeagueService _leagueService = leagueService;
    private readonly IValidator<CountryFormViewModel> _countryValidator = countryValidator;
    private readonly IValidator<LeagueFormViewModel> _leagueValidator = leagueValidator;
    private readonly IValidator<TeamFormViewModel> _teamValidator = teamValidator;

    public async Task<IActionResult> Index(
        TeamGender gender = TeamGender.Men,
        CancellationToken cancellationToken = default)
    {
        gender = NormalizeGender(gender);
        var countries = await _countryService.GetCountriesWithLeaguesAndTeamsAsync(gender, cancellationToken);

        ViewBag.SelectedGender = gender;
        return View(countries);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> QuickCreate(
        [FromBody] QuickCreateTeamRequest? request,
        CancellationToken cancellationToken = default)
    {
        if (request is null)
        {
            return BadRequest(new { error = "Некорректные данные запроса." });
        }

        var result = await _teamService.CreateTeamAsync(
            new CreateTeamRequest(request.TeamName ?? string.Empty, request.Stars, request.LeagueId),
            cancellationToken);

        if (result.IsFailure)
        {
            return BadRequest(new { error = result.ToErrorMessage() });
        }

        var created = result.Value;
        return Ok(new
        {
            id = created.Id,
            name = created.Name,
            stars = created.Stars,
            leagueId = created.LeagueId,
            leagueName = created.League?.Name ?? string.Empty,
            countryName = created.League?.Country?.Name ?? string.Empty,
            gender = (int)(created.League?.Gender ?? TeamGender.Men)
        });
    }

    #region Country CRUD

    public IActionResult CreateCountry(TeamGender gender = TeamGender.Men)
    {
        var model = new CountryFormViewModel { Gender = NormalizeGender(gender) };
        return Request.IsModalRequest()
            ? PartialView("_CountryFormModal", model)
            : View("CountryForm", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCountry(
        CountryFormViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (!await ModelState.ValidateAsync(_countryValidator, model, cancellationToken))
        {
            return CountryFormResult(model, isFailure: true);
        }

        var result = await _countryService.CreateCountryAsync(model.ToCreateRequest(), cancellationToken);
        if (result.IsFailure)
        {
            ModelState.AddDomainErrors(result.Errors);
            return CountryFormResult(model, isFailure: true);
        }

        TempData["Success"] = $"Страна «{result.Value.Name}» добавлена.";
        return IndexSuccessResult(model.Gender);
    }

    public async Task<IActionResult> EditCountry(
        int id,
        TeamGender gender = TeamGender.Men,
        CancellationToken cancellationToken = default)
    {
        var result = await _countryService.GetCountryByIdAsync(id, cancellationToken);
        if (result.IsFailure)
        {
            return NotFound();
        }

        var model = new CountryFormViewModel
        {
            Id = result.Value.Id,
            Name = result.Value.Name,
            Gender = NormalizeGender(gender)
        };

        return Request.IsModalRequest()
            ? PartialView("_CountryFormModal", model)
            : View("CountryForm", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditCountry(
        int id,
        CountryFormViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (model.Id.HasValue && model.Id.Value != id)
        {
            return BadRequest();
        }

        model.Id = id;

        if (!await ModelState.ValidateAsync(_countryValidator, model, cancellationToken))
        {
            return CountryFormResult(model, isFailure: true);
        }

        var result = await _countryService.UpdateCountryAsync(model.ToUpdateRequest(id), cancellationToken);
        if (result.IsFailure)
        {
            ModelState.AddDomainErrors(result.Errors);
            return CountryFormResult(model, isFailure: true);
        }

        TempData["Success"] = $"Страна «{result.Value.Name}» обновлена.";
        return IndexSuccessResult(model.Gender);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCountry(
        int id,
        TeamGender gender = TeamGender.Men,
        CancellationToken cancellationToken = default)
    {
        gender = NormalizeGender(gender);

        var result = await _countryService.DeleteCountryAsync(id, cancellationToken);
        if (result.IsFailure)
        {
            TempData["Error"] = result.ToErrorMessage();
        }
        else
        {
            TempData["Success"] = $"Страна «{result.Value.Name}» удалена.";
        }

        return RedirectToAction(nameof(Index), new { gender });
    }

    #endregion

    #region League CRUD

    public Task<IActionResult> CreateLeague(
        int? countryId,
        TeamGender gender = TeamGender.Men,
        CancellationToken cancellationToken = default) =>
        LeagueFormViewAsync(new LeagueFormViewModel
        {
            CountryId = countryId ?? 0,
            Gender = NormalizeGender(gender)
        }, cancellationToken);

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateLeague(
        LeagueFormViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (!await ModelState.ValidateAsync(_leagueValidator, model, cancellationToken))
        {
            return await LeagueFormViewAsync(model, cancellationToken, isFailure: true);
        }

        var result = await _leagueService.CreateLeagueAsync(model.ToCreateRequest(), cancellationToken);
        if (result.IsFailure)
        {
            ModelState.AddDomainErrors(result.Errors);
            return await LeagueFormViewAsync(model, cancellationToken, isFailure: true);
        }

        TempData["Success"] = $"Лига «{result.Value.Name}» добавлена.";
        return IndexSuccessResult(result.Value.Gender);
    }

    public async Task<IActionResult> EditLeague(
        int id,
        CancellationToken cancellationToken = default)
    {
        var result = await _leagueService.GetLeagueByIdAsync(id, cancellationToken);
        if (result.IsFailure)
        {
            return NotFound();
        }

        var league = result.Value;
        return await LeagueFormViewAsync(new LeagueFormViewModel
        {
            Id = league.Id,
            Name = league.Name,
            CountryId = league.CountryId,
            Gender = league.Gender
        }, cancellationToken);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditLeague(
        int id,
        LeagueFormViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (model.Id.HasValue && model.Id.Value != id)
        {
            return BadRequest();
        }

        model.Id = id;

        if (!await ModelState.ValidateAsync(_leagueValidator, model, cancellationToken))
        {
            return await LeagueFormViewAsync(model, cancellationToken, isFailure: true);
        }

        var result = await _leagueService.UpdateLeagueAsync(model.ToUpdateRequest(id), cancellationToken);
        if (result.IsFailure)
        {
            ModelState.AddDomainErrors(result.Errors);
            return await LeagueFormViewAsync(model, cancellationToken, isFailure: true);
        }

        TempData["Success"] = $"Лига «{result.Value.Name}» обновлена.";
        return IndexSuccessResult(result.Value.Gender);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteLeague(
        int id,
        TeamGender gender = TeamGender.Men,
        CancellationToken cancellationToken = default)
    {
        gender = NormalizeGender(gender);

        var result = await _leagueService.DeleteLeagueAsync(id, cancellationToken);
        if (result.IsFailure)
        {
            TempData["Error"] = result.ToErrorMessage();
            return RedirectToAction(nameof(Index), new { gender });
        }

        TempData["Success"] = $"Лига «{result.Value.Name}» удалена.";
        return RedirectToAction(nameof(Index), new { gender = result.Value.Gender });
    }

    #endregion

    #region Team CRUD

    public async Task<IActionResult> CreateTeam(
        int? leagueId,
        TeamGender gender = TeamGender.Men,
        CancellationToken cancellationToken = default)
    {
        gender = NormalizeGender(gender);

        if (leagueId.HasValue)
        {
            var leagueResult = await _leagueService.GetLeagueByIdAsync(leagueId.Value, cancellationToken);
            if (leagueResult.IsSuccess)
            {
                gender = leagueResult.Value.Gender;
            }
        }

        return await TeamFormViewAsync(new TeamFormViewModel
        {
            LeagueId = leagueId ?? 0,
            Stars = "3.0",
            Gender = gender
        }, cancellationToken);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateTeam(
        TeamFormViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (!await ModelState.ValidateAsync(_teamValidator, model, cancellationToken))
        {
            return await TeamFormViewAsync(model, cancellationToken, isFailure: true);
        }

        var result = await _teamService.CreateTeamAsync(model.ToCreateRequest(), cancellationToken);
        if (result.IsFailure)
        {
            ModelState.AddDomainErrors(result.Errors);
            return await TeamFormViewAsync(model, cancellationToken, isFailure: true);
        }

        TempData["Success"] = $"Команда «{result.Value.Name}» добавлена.";
        return IndexSuccessResult(result.Value.League?.Gender ?? model.Gender);
    }

    public async Task<IActionResult> EditTeam(
        int id,
        CancellationToken cancellationToken = default)
    {
        var result = await _teamService.GetTeamByIdAsync(id, cancellationToken);
        if (result.IsFailure)
        {
            return NotFound();
        }

        var team = result.Value;
        return await TeamFormViewAsync(new TeamFormViewModel
        {
            Id = team.Id,
            Name = team.Name,
            Stars = team.Stars.ToString("0.0", CultureInfo.InvariantCulture),
            LeagueId = team.LeagueId,
            Gender = team.League?.Gender ?? TeamGender.Men
        }, cancellationToken);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditTeam(
        int id,
        TeamFormViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (model.Id.HasValue && model.Id.Value != id)
        {
            return BadRequest();
        }

        model.Id = id;

        if (!await ModelState.ValidateAsync(_teamValidator, model, cancellationToken))
        {
            return await TeamFormViewAsync(model, cancellationToken, isFailure: true);
        }

        var result = await _teamService.UpdateTeamAsync(model.ToUpdateRequest(id), cancellationToken);
        if (result.IsFailure)
        {
            ModelState.AddDomainErrors(result.Errors);
            return await TeamFormViewAsync(model, cancellationToken, isFailure: true);
        }

        TempData["Success"] = $"Команда «{result.Value.Name}» обновлена.";
        return IndexSuccessResult(result.Value.League?.Gender ?? model.Gender);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteTeam(
        int id,
        TeamGender gender = TeamGender.Men,
        CancellationToken cancellationToken = default)
    {
        gender = NormalizeGender(gender);

        var result = await _teamService.DeleteTeamAsync(id, cancellationToken);
        if (result.IsFailure)
        {
            TempData["Error"] = result.ToErrorMessage();
            return RedirectToAction(nameof(Index), new { gender });
        }

        TempData["Success"] = $"Команда «{result.Value.Name}» удалена.";
        return RedirectToAction(nameof(Index), new { gender = result.Value.League?.Gender ?? gender });
    }

    #endregion

    private static TeamGender NormalizeGender(TeamGender gender) =>
        Enum.IsDefined(gender) ? gender : TeamGender.Men;

    private IActionResult CountryFormResult(CountryFormViewModel model, bool isFailure = false)
    {
        if (Request.IsModalRequest())
        {
            if (isFailure)
            {
                Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
            }

            return PartialView("_CountryFormModal", model);
        }

        return View("CountryForm", model);
    }

    private IActionResult IndexSuccessResult(TeamGender gender) =>
        Request.IsModalRequest()
            ? Ok(new { redirectUrl = Url.Action(nameof(Index), new { gender }) })
            : RedirectToAction(nameof(Index), new { gender });

    private async Task<IActionResult> LeagueFormViewAsync(
        LeagueFormViewModel model,
        CancellationToken cancellationToken,
        bool isFailure = false)
    {
        var countries = await _countryService.GetAllCountriesAsync(cancellationToken);
        model.Countries = countries
            .Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Name,
                Selected = c.Id == model.CountryId
            })
            .ToList();

        if (Request.IsModalRequest())
        {
            if (isFailure)
            {
                Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
            }

            return PartialView("_LeagueFormModal", model);
        }

        return View("LeagueForm", model);
    }

    private async Task<IActionResult> TeamFormViewAsync(
        TeamFormViewModel model,
        CancellationToken cancellationToken,
        bool isFailure = false)
    {
        var leagues = await _leagueService.GetLeaguesByGenderAsync(
            NormalizeGender(model.Gender),
            cancellationToken);

        model.Leagues = leagues
            .Select(l => new SelectListItem
            {
                Value = l.Id.ToString(),
                Text = $"{l.Country?.Name} — {l.Name}",
                Selected = l.Id == model.LeagueId
            })
            .ToList();

        var parsedStars = model.ParsedStars;
        model.StarOptions = Enumerable.Range(1, 10)
            .Select(i => i * 0.5m)
            .Select(s => new SelectListItem
            {
                Value = s.ToString("0.0", CultureInfo.InvariantCulture),
                Text = $"{s:0.0} ★",
                Selected = parsedStars == s
            })
            .ToList();

        if (Request.IsModalRequest())
        {
            if (isFailure)
            {
                Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
            }

            return PartialView("_TeamFormModal", model);
        }

        return View("TeamForm", model);
    }

    public sealed record QuickCreateTeamRequest(int LeagueId, string TeamName, decimal Stars);
}
