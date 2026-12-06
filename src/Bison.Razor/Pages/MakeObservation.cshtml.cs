using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Bison.Infrastructure.Services;
using System.ComponentModel.DataAnnotations;

namespace Bison.Razor.Pages;

[Authorize]
public class MakeObservationModel : PageModel {
    private readonly IObservationService _service;

    public MakeObservationModel(IObservationService service) {
        _service = service;
    }

    [BindProperty]
    [Required]
    public string description { get; set; } = string.Empty;

    [BindProperty]
    [Required]
    public string? License { get; set; }

    public void OnGet() {}

    // What happens once an individual rediceds to post their observation
    public IActionResult OnPost() {
        if (!ModelState.IsValid) {
            return Page();
        }

        _service.CreateObervation(
            User.Identity!.Name!,
            description,
            License!
        );

        return RedirectToPage("Public");
    }
}