using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TournamentApp.Application.Interfaces;
using TournamentApp.Domain.Models;
using TournamentApp.Domain.Models.Tournaments;

namespace TournamentApp.Web.Controllers;

public class TeamsController(ITeamService teamService) : Controller
{
    private readonly ITeamService _teamService = teamService;

    public async Task<IActionResult> Index(Tournament.TeamGender gender = Tournament.TeamGender.Men)
    {
        var countries = await _teamService.GetCountriesWithLeaguesAndTeamsAsync(gender);
        ViewBag.SelectedGender = gender;
        return View(countries);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> QuickCreate([FromBody] QuickCreateTeamRequest? request)
    {
        if (request == null || request.LeagueId <= 0)
        {
            return BadRequest(new { error = "Выберите лигу." });
        }

        var teamName = request.TeamName?.Trim() ?? string.Empty;
        if (string.IsNullOrEmpty(teamName) || teamName.Length > 100)
        {
            return BadRequest(new { error = "Введите название команды (до 100 символов)." });
        }

        if (!_teamService.IsValidStars(request.Stars))
        {
            return BadRequest(new { error = "Количество звёзд должно быть от 0.5 до 5.0 с шагом 0.5." });
        }

        try
        {
            var created = await _teamService.QuickCreateTeamAsync(request.LeagueId, teamName, request.Stars);

            return Ok(new
            {
                id = created.Id,
                name = created.Name,
                stars = created.Stars,
                leagueId = created.LeagueId,
                leagueName = created.League?.Name ?? string.Empty,
                countryName = created.League?.Country?.Name ?? string.Empty,
                gender = (int)(created.League?.Gender ?? Tournament.TeamGender.Men)
            });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    #region Country CRUD

    public IActionResult CreateCountry(Tournament.TeamGender gender = Tournament.TeamGender.Men)
    {
        ViewBag.SelectedGender = gender;
        ViewBag.IsEdit = false;
        return View("CountryForm", new Country());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCountry(Country country, Tournament.TeamGender gender = Tournament.TeamGender.Men)
    {
        if (ModelState.IsValid)
        {
            var created = await _teamService.CreateCountryAsync(country);
            TempData["Success"] = $"Страна «{created.Name}» добавлена.";
            return RedirectToAction(nameof(Index), new { gender });
        }

        ViewBag.SelectedGender = gender;
        ViewBag.IsEdit = false;
        return View("CountryForm", country);
    }

    public async Task<IActionResult> EditCountry(int id, Tournament.TeamGender gender = Tournament.TeamGender.Men)
    {
        var country = await _teamService.GetCountryByIdAsync(id);
        if (country == null)
        {
            return NotFound();
        }

        ViewBag.SelectedGender = gender;
        ViewBag.IsEdit = true;
        return View("CountryForm", country);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditCountry(int id, Country country, Tournament.TeamGender gender = Tournament.TeamGender.Men)
    {
        if (id != country.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            var updated = await _teamService.UpdateCountryAsync(id, country);
            if (updated == null)
            {
                return NotFound();
            }

            TempData["Success"] = $"Страна «{updated.Name}» обновлена.";
            return RedirectToAction(nameof(Index), new { gender });
        }

        ViewBag.SelectedGender = gender;
        ViewBag.IsEdit = true;
        return View("CountryForm", country);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCountry(int id, Tournament.TeamGender gender = Tournament.TeamGender.Men)
    {
        var deleted = await _teamService.DeleteCountryAsync(id);
        if (deleted == null)
        {
            TempData["Error"] = "Страна не найдена.";
            return RedirectToAction(nameof(Index), new { gender });
        }

        TempData["Success"] = $"Страна «{deleted.Name}» удалена.";
        return RedirectToAction(nameof(Index), new { gender });
    }

    #endregion

    #region League CRUD

    public async Task<IActionResult> CreateLeague(int? countryId, Tournament.TeamGender gender = Tournament.TeamGender.Men)
    {
        await PopulateCountriesAsync(countryId);
        ViewBag.SelectedGender = gender;
        ViewBag.IsEdit = false;
        return View("LeagueForm", new League
        {
            CountryId = countryId ?? 0,
            Gender = gender
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateLeague(League league)
    {
        if (!await _teamService.CountryExistsAsync(league.CountryId))
        {
            ModelState.AddModelError(nameof(League.CountryId), "Выберите существующую страну.");
        }

        if (ModelState.IsValid)
        {
            var created = await _teamService.CreateLeagueAsync(league);
            TempData["Success"] = $"Лига «{created.Name}» добавлена.";
            return RedirectToAction(nameof(Index), new { gender = created.Gender });
        }

        await PopulateCountriesAsync(league.CountryId);
        ViewBag.SelectedGender = league.Gender;
        ViewBag.IsEdit = false;
        return View("LeagueForm", league);
    }

    public async Task<IActionResult> EditLeague(int id)
    {
        var league = await _teamService.GetLeagueByIdAsync(id);
        if (league == null)
        {
            return NotFound();
        }

        await PopulateCountriesAsync(league.CountryId);
        ViewBag.SelectedGender = league.Gender;
        ViewBag.IsEdit = true;
        return View("LeagueForm", league);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditLeague(int id, League league)
    {
        if (id != league.Id)
        {
            return NotFound();
        }

        if (!await _teamService.CountryExistsAsync(league.CountryId))
        {
            ModelState.AddModelError(nameof(League.CountryId), "Выберите существующую страну.");
        }

        if (ModelState.IsValid)
        {
            var updated = await _teamService.UpdateLeagueAsync(id, league);
            if (updated == null)
            {
                return NotFound();
            }

            TempData["Success"] = $"Лига «{updated.Name}» обновлена.";
            return RedirectToAction(nameof(Index), new { gender = updated.Gender });
        }

        await PopulateCountriesAsync(league.CountryId);
        ViewBag.SelectedGender = league.Gender;
        ViewBag.IsEdit = true;
        return View("LeagueForm", league);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteLeague(int id, Tournament.TeamGender gender = Tournament.TeamGender.Men)
    {
        var deleted = await _teamService.DeleteLeagueAsync(id);
        if (deleted == null)
        {
            TempData["Error"] = "Лига не найдена.";
            return RedirectToAction(nameof(Index), new { gender });
        }

        TempData["Success"] = $"Лига «{deleted.Name}» удалена.";
        return RedirectToAction(nameof(Index), new { gender = deleted.Gender });
    }

    #endregion

    #region Team CRUD

    public async Task<IActionResult> CreateTeam(int? leagueId, Tournament.TeamGender gender = Tournament.TeamGender.Men)
    {
        if (leagueId.HasValue)
        {
            var selectedLeague = await _teamService.GetLeagueByIdAsync(leagueId.Value);
            if (selectedLeague != null)
            {
                gender = selectedLeague.Gender;
            }
        }

        var model = new Team
        {
            LeagueId = leagueId ?? 0,
            Stars = 3.0m
        };

        await PopulateTeamFormViewDataAsync(gender, model.LeagueId, model.Stars, isEdit: false);
        return View("TeamForm", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateTeam(Team team, Tournament.TeamGender gender = Tournament.TeamGender.Men)
    {
        if (!_teamService.IsValidStars(team.Stars))
        {
            ModelState.AddModelError(nameof(Team.Stars), "Количество звёзд должно быть от 0.5 до 5.0 с шагом 0.5.");
        }

        var league = await _teamService.GetLeagueByIdAsync(team.LeagueId);
        if (league == null)
        {
            ModelState.AddModelError(nameof(Team.LeagueId), "Выберите существующую лигу.");
        }

        if (ModelState.IsValid && league != null)
        {
            var created = await _teamService.CreateTeamAsync(team);
            TempData["Success"] = $"Команда «{created.Name}» добавлена.";
            return RedirectToAction(nameof(Index), new { gender = league.Gender });
        }

        await PopulateTeamFormViewDataAsync(league?.Gender ?? gender, team.LeagueId, team.Stars, isEdit: false);
        return View("TeamForm", team);
    }

    public async Task<IActionResult> EditTeam(int id)
    {
        var team = await _teamService.GetTeamByIdAsync(id);
        if (team == null)
        {
            return NotFound();
        }

        var gender = team.League?.Gender ?? Tournament.TeamGender.Men;
        await PopulateTeamFormViewDataAsync(gender, team.LeagueId, team.Stars, isEdit: true);
        return View("TeamForm", team);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditTeam(int id, Team team, Tournament.TeamGender gender = Tournament.TeamGender.Men)
    {
        if (id != team.Id)
        {
            return NotFound();
        }

        if (!_teamService.IsValidStars(team.Stars))
        {
            ModelState.AddModelError(nameof(Team.Stars), "Количество звёзд должно быть от 0.5 до 5.0 с шагом 0.5.");
        }

        var league = await _teamService.GetLeagueByIdAsync(team.LeagueId);
        if (league == null)
        {
            ModelState.AddModelError(nameof(Team.LeagueId), "Выберите существующую лигу.");
        }

        if (ModelState.IsValid && league != null)
        {
            var updated = await _teamService.UpdateTeamAsync(id, team);
            if (updated == null)
            {
                return NotFound();
            }

            TempData["Success"] = $"Команда «{updated.Name}» обновлена.";
            return RedirectToAction(nameof(Index), new { gender = league.Gender });
        }

        await PopulateTeamFormViewDataAsync(league?.Gender ?? gender, team.LeagueId, team.Stars, isEdit: true);
        return View("TeamForm", team);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteTeam(int id, Tournament.TeamGender gender = Tournament.TeamGender.Men)
    {
        var deleted = await _teamService.DeleteTeamAsync(id);
        if (deleted == null)
        {
            TempData["Error"] = "Команда не найдена.";
            return RedirectToAction(nameof(Index), new { gender });
        }

        TempData["Success"] = $"Команда «{deleted.Name}» удалена.";
        return RedirectToAction(nameof(Index), new { gender = deleted.League?.Gender ?? gender });
    }

    #endregion

    private async Task PopulateCountriesAsync(int? selectedCountryId)
    {
        var countries = await _teamService.GetAllCountriesAsync();
        ViewBag.Countries = new SelectList(countries, nameof(Country.Id), nameof(Country.Name), selectedCountryId);
    }

    private async Task PopulateTeamFormViewDataAsync(
        Tournament.TeamGender gender,
        int? selectedLeagueId,
        decimal? selectedStars,
        bool isEdit)
    {
        var leagues = await _teamService.GetLeaguesByGenderAsync(gender);

        ViewBag.Leagues = leagues.Select(l => new SelectListItem
        {
            Value = l.Id.ToString(),
            Text = $"{l.Country?.Name} — {l.Name}",
            Selected = l.Id == selectedLeagueId
        }).ToList();

        ViewBag.StarOptions = Enumerable.Range(1, 10)
            .Select(i => i * 0.5m)
            .Select(s => new SelectListItem
            {
                Value = s.ToString("0.0", CultureInfo.CurrentCulture),
                Text = $"{s:0.0} ★",
                Selected = selectedStars == s
            })
            .ToList();

        ViewBag.SelectedGender = gender;
        ViewBag.IsEdit = isEdit;
    }

    public record QuickCreateTeamRequest(int LeagueId, string TeamName, decimal Stars);
}
