using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FilmLogg.ViewModels;

public class CastManageViewModel
{
    public int MovieId { get; set; }
    public string MovieTitle { get; set; } = string.Empty;

    // Visning: nuvarande skådespelare och valbara skådespelare
    public List<CastMemberViewModel> Cast { get; set; } = new();
    public List<SelectListItem> Actors { get; set; } = new();

    // Formulär: ny koppling
    [Range(1, int.MaxValue, ErrorMessage = "Välj en skådespelare.")]
    [Display(Name = "Skådespelare")]
    public int ActorId { get; set; }

    [Required(ErrorMessage = "Rollnamn måste anges.")]
    [StringLength(100, ErrorMessage = "Rollnamnet får vara högst 100 tecken.")]
    [Display(Name = "Roll")]
    public string RoleName { get; set; } = string.Empty;
}