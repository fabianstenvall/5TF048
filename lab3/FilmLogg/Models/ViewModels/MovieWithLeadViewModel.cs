using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FilmLogg.ViewModels;

public class MovieWithLeadViewModel : MovieFormViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Välj en skådespelare.")]
    [Display(Name = "Huvudroll (skådespelare)")]
    public int ActorId { get; set; }

    [Required(ErrorMessage = "Rollnamn måste anges.")]
    [StringLength(100, ErrorMessage = "Rollnamnet får vara högst 100 tecken.")]
    [Display(Name = "Rollnamn")]
    public string RoleName { get; set; } = string.Empty;

    public List<SelectListItem> Actors { get; set; } = new();
}