using Microsoft.AspNetCore.Mvc;
using TournamentApp.Application.Interfaces;
using TournamentApp.Domain.Models.Tournaments;

namespace TournamentApp.Web.Controllers;

public class TournamentsController(
    ITournamentService tournamentService,
    IParticipantService participantService,
    IMatchService matchService,
    IStatisticsService statisticsService,
    ITeamService teamService) : Controller
{
    private readonly ITournamentService _tournamentService = tournamentService;
    private readonly IParticipantService _participantService = participantService;
    private readonly IMatchService _matchService = matchService;
    private readonly IStatisticsService _statisticsService = statisticsService;
    private readonly ITeamService _teamService = teamService;

    public async Task<IActionResult> Index(int? participantCount, List<int>? participantIds)
    {
        int? normalizedCount = participantCount is > 0 ? participantCount : null;
        var selectedIds = participantIds?.Where(id => id > 0).Distinct().ToList() ?? [];

        var tournaments = await _tournamentService.GetAllTournamentsAsync(normalizedCount, selectedIds);
        var participants = await _participantService.GetAllParticipantsAsync();

        ViewBag.Participants = participants;
        ViewBag.SelectedParticipantCount = normalizedCount;
        ViewBag.SelectedParticipantIds = selectedIds;

        return View(tournaments);
    }

    public async Task<IActionResult> Create()
    {
        await PopulateCreateViewDataAsync();
        return View(new Tournament());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Tournament tournament, List<int> participantIds, Dictionary<int, string> teamNames)
    {
        if (string.IsNullOrWhiteSpace(tournament.Name))
        {
            tournament.Name = tournament.StartDate.ToString("dd.MM.yyyy");
        }

        if (ModelState.IsValid)
        {
            if (participantIds == null || participantIds.Count < 3 || participantIds.Count > 5)
            {
                ModelState.AddModelError("", "Выберите от 3 до 5 участников");
                await PopulateCreateViewDataAsync();
                return View(tournament);
            }

            if (participantIds.Any(id => !teamNames.TryGetValue(id, out var teamName) || string.IsNullOrWhiteSpace(teamName)))
            {
                ModelState.AddModelError("", "Выберите команду из справочника для каждого участника");
                await PopulateCreateViewDataAsync();
                return View(tournament);
            }

            try
            {
                await _tournamentService.CreateTournamentAsync(tournament, participantIds, teamNames);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Ошибка при создании турнира: " + ex.Message);
            }
        }

        await PopulateCreateViewDataAsync();
        return View(tournament);
    }

    private async Task PopulateCreateViewDataAsync()
    {
        ViewBag.Participants = await _participantService.GetAllParticipantsAsync();
        ViewBag.Teams = await _teamService.GetAllTeamsWithLeagueAsync();
        ViewBag.Leagues = await _teamService.GetAllLeaguesWithCountryAsync();
    }

    public async Task<IActionResult> Details(int id)
    {
        var tournament = await _tournamentService.GetTournamentByIdAsync(id);
        if (tournament == null)
        {
            return NotFound();
        }

        return View(tournament);
    }

    public async Task<IActionResult> Standings(int id)
    {
        var tournament = await _tournamentService.GetTournamentByIdAsync(id);
        if (tournament == null)
        {
            return NotFound();
        }

        var standings = await _statisticsService.GetTournamentStandingsAsync(id);
        ViewBag.Tournament = tournament;
        ViewBag.Standings = standings;
        return View();
    }

    public async Task<IActionResult> Matches(int id)
    {
        var matches = await _matchService.GetTournamentMatchesAsync(id);
        var tournament = await _tournamentService.GetTournamentByIdAsync(id);

        if (tournament == null)
        {
            return NotFound();
        }

        ViewBag.Tournament = tournament;
        return View(matches);
    }

    public async Task<IActionResult> Edit(int id, string? returnUrl = null)
    {
        var tournament = await _tournamentService.GetTournamentByIdAsync(id);
        if (tournament == null)
        {
            return NotFound();
        }

        var participants = await _participantService.GetAllParticipantsAsync();
        ViewBag.Participants = participants;
        ViewBag.ReturnUrl = ResolveSafeReturnUrl(returnUrl);
        return View(tournament);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Tournament tournament, string? returnUrl = null)
    {
        if (id != tournament.Id)
        {
            return NotFound();
        }

        var safeReturnUrl = ResolveSafeReturnUrl(returnUrl);

        if (ModelState.IsValid)
        {
            var success = await _tournamentService.UpdateTournamentAsync(id, tournament);
            if (success)
            {
                return safeReturnUrl != null ? LocalRedirect(safeReturnUrl) : RedirectToAction(nameof(Index));
            }
            else
            {
                return NotFound();
            }
        }

        var participants = await _participantService.GetAllParticipantsAsync();
        ViewBag.Participants = participants;
        ViewBag.ReturnUrl = safeReturnUrl;
        return View(tournament);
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

    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var tournament = await _tournamentService.GetTournamentByIdAsync(id);
            if (tournament == null)
            {

                TempData["Error"] = $"Турнир с ID {id} не найден в базе данных.";
                return RedirectToAction(nameof(Index));
            }

            return View(tournament);
        }
        catch (Exception ex)
        {

            TempData["Error"] = $"Ошибка при получении турнира: {ex.Message}";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            var success = await _tournamentService.DeleteTournamentAsync(id);
            if (!success)
            {
                TempData["Error"] = $"Не удалось удалить турнир с ID {id}. Возможно, он уже был удален.";
                return RedirectToAction(nameof(Index));
            }

            TempData["Success"] = "Турнир успешно удален!";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Ошибка при удалении турнира: {ex.Message}";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> GeneratePlayoff(int id)
    {
        var success = await _tournamentService.GeneratePlayoffAsync(id);
        if (!success)
        {
            TempData["Error"] = "Не удалось сгенерировать плей-офф. Возможно, он уже был создан.";
        }
        else
        {
            TempData["Success"] = "Плей-офф успешно сгенерирован!";
        }

        return RedirectToAction(nameof(Matches), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> GenerateFinal(int id)
    {
        var success = await _matchService.GenerateFinalAsync(id);
        if (!success)
        {
            TempData["Error"] = "Не удалось создать финальный матч. Возможно, он уже был создан.";
        }
        else
        {
            TempData["Success"] = "Финальный матч успешно создан!";
        }

        return RedirectToAction(nameof(Matches), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> GenerateRandomGroupResults(int id)
    {
        var success = await _tournamentService.GenerateRandomGroupResultsAsync(id);
        if (!success)
        {
            TempData["Error"] = "Не удалось сгенерировать случайные результаты. Возможно, все матчи уже завершены.";
        }
        else
        {
            TempData["Success"] = "Случайные результаты для групповых матчей успешно сгенерированы!";
        }

        return RedirectToAction(nameof(Matches), new { id });
    }


}
