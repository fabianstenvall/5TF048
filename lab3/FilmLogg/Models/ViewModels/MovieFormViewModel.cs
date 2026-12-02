using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FilmLogg.ViewModels;

public class MovieFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Titel måste anges.")]
    [StringLength(200, ErrorMessage = "Titeln får vara högst 200 tecken.")]
    [Display(Name = "Titel")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Utgivningsår måste anges.")]
    [Range(1888, 2100, ErrorMessage = "Utgivningsåret måste vara mellan 1888 och 2100.")]
    [Display(Name = "Utgivningsår")]
    public int? ReleaseYear { get; set; }

    [Required(ErrorMessage = "Speltid måste anges.")]
    [Range(1, 600, ErrorMessage = "Speltiden måste vara mellan 1 och 600 minuter.")]
    [Display(Name = "Speltid (minuter)")]
    public int? RuntimeMinutes { get; set; }

    [Display(Name = "Studio")]
    public int? StudioId { get; set; }

    public List<SelectListItem> Studios { get; set; } = new();
}