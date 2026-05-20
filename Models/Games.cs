using System.ComponentModel.DataAnnotations;

namespace GamesShow.Models;

public class Game
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O titulo é obrigatório")]
    [StringLength(500, MinimumLength = 2, ErrorMessage = "O minimo de caracteres e 2")]
    public string Title { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    public DateTime ReleaseDate { get; set; }

    public List<Genre> Genres { get; set; } = [];

}