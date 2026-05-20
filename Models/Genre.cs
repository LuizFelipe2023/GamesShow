using System.ComponentModel.DataAnnotations;

namespace GamesShow.Models;

public class Genre
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Nome obrigatório")]
    [StringLength(255, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    public List<Game> Games { get; set; } = [];
}