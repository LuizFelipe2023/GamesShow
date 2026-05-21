using GamesShow.Models;
using GamesShow.Services;
using Microsoft.AspNetCore.Mvc;
namespace GamesShow.Controllers;

using Microsoft.AspNetCore.Authorization;
[Authorize]
public class GenreController : Controller
{
    private readonly GenreService _service;
    private readonly ILogger<GenreController> _logger;

    public GenreController(
        GenreService service,
        ILogger<GenreController> logger)
    {
        _service = service;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        try
        {
            var genres = await _service.GetAllAsync();

            _logger.LogInformation("Genres carregados com sucesso");

            return View(genres);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao carregar genres");

            return View(new List<Genre>());
        }
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Store(Genre genre)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("ModelState inválido");

                foreach (var erro in ModelState.Values)
                {
                    foreach (var item in erro.Errors)
                    {
                        _logger.LogWarning(item.ErrorMessage);
                    }
                }

                return View("Create", genre);
            }

            await _service.CreateAsync(genre);

            // CORRIGIDO: "Sucess Message" corrigido para "SuccessMessage"
            TempData["SuccessMessage"] = "Genre created successfully!";

            _logger.LogInformation(
                "Genre criado: {Name}",
                genre.Name);

            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Erro ao criar genre");

            return View("Create", genre);
        }
    }

    public async Task<IActionResult> Edit(int id)
    {
        try
        {
            var genre = await _service.GetByIdAsync(id);

            if (genre == null)
            {
                _logger.LogWarning(
                    "Genre não encontrado: {Id}",
                    id);

                return NotFound();
            }

            return View(genre);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Erro ao abrir edição");

            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    public async Task<IActionResult> Update(Genre genre)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Model inválido");

                return View("Edit", genre);
            }

            await _service.UpdateAsync(genre);

            // ADICIONADO: Mensagem de sucesso ao atualizar
            TempData["SuccessMessage"] = "Genre updated successfully!";

            _logger.LogInformation(
                "Genre atualizado: {Id}",
                genre.Id);

            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Erro ao atualizar genre");

            return View("Edit", genre);
        }
    }

    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var genre = await _service.GetByIdAsync(id);

            if (genre == null)
            {
                _logger.LogWarning(
                    "Genre não encontrado");

                return NotFound();
            }

            return View(genre);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Erro ao carregar delete");

            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await _service.DeleteAsync(id);

            TempData["SuccessMessage"] = "Genre deleted successfully!";

            _logger.LogInformation(
                "Genre deletado: {Id}",
                id);

            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Erro ao deletar genre");

            return RedirectToAction(nameof(Index));
        }
    }
}