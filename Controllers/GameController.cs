using GamesShow.Models;
using GamesShow.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GamesShow.Controllers;

using Microsoft.AspNetCore.Authorization;

[Authorize]
public class GameController : Controller
{
    private readonly GameService _service;
    private readonly ILogger<GameController> _logger;

    public GameController(
        GameService service,
        ILogger<GameController> logger)
    {
        _service = service;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        var games = await _service.GetAllAsync();

        return View(games);
    }

    public async Task<IActionResult> Create()
    {
        await LoadGenres();

        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Store(
        Game game,
        List<int> genreIds)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                await LoadGenres();

                return View("Create", game);
            }

            var genres = await _service.GetGenresAsync();

            game.Genres = genres
                .Where(g => genreIds.Contains(g.Id))
                .ToList();

            await _service.CreateAsync(game);

            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao criar game");

            await LoadGenres();

            return View("Create", game);
        }
    }

    public async Task<IActionResult> Edit(int id)
    {
        var game = await _service.GetByIdAsync(id);

        if (game == null)
        {
            return NotFound();
        }

        await LoadGenres();

        ViewBag.SelectedGenres = game.Genres
            .Select(g => g.Id)
            .ToList();

        return View(game);
    }

    [HttpPost]
    public async Task<IActionResult> Update(
        Game game,
        List<int> genreIds)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                await LoadGenres();

                return View("Edit", game);
            }

            var existingGame =
                await _service.GetByIdAsync(game.Id);

            if (existingGame == null)
            {
                return NotFound();
            }

            existingGame.Title = game.Title.Trim();
            existingGame.Description = game.Description;
            existingGame.ReleaseDate = game.ReleaseDate;

            var genres = await _service.GetGenresAsync();

            existingGame.Genres = genres
                .Where(g => genreIds.Contains(g.Id))
                .ToList();

            await _service.UpdateAsync(existingGame);

            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao atualizar game");

            await LoadGenres();

            return View("Edit", game);
        }
    }

    public async Task<IActionResult> Delete(int id)
    {
        var game = await _service.GetByIdAsync(id);

        if (game == null)
        {
            return NotFound();
        }

        return View(game);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await _service.DeleteAsync(id);

            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao deletar game");

            return RedirectToAction(nameof(Index));
        }
    }

    private async Task LoadGenres()
    {
        var genres = await _service.GetGenresAsync();

        ViewBag.Genres = genres.Select(g =>
            new SelectListItem
            {
                Value = g.Id.ToString(),
                Text = g.Name
            });
    }
}