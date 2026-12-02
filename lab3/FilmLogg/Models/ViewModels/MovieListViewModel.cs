using FilmLogg.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FilmLogg.ViewModels;

public class MovieListViewModel
{
    public List<Movie> Movies { get; set; } = new();

    public string? Search { get; set; }
    public int? StudioId { get; set; }
    public string SortOrder { get; set; } = "title";

    public List<SelectListItem> Studios { get; set; } = new();
    public List<SelectListItem> SortOptions { get; set; } = new();
}