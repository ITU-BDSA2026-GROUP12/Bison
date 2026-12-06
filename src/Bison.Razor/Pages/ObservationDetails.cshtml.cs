using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Bison.Core.Model;
using Bison.Infrastructure.DTOs;
using Bison.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;

namespace Bison.Razor.Pages;

public class ObservationDetailsModel : PageModel
{
    private readonly IObservationService _service;

    public ObservationDetailsDTO? Observation { get; set; }

    public List<Taxon> Taxons { get; set; } = new();

    public ObservationDetailsModel(IObservationService service)
    {
        _service = service;
    }

    public IActionResult OnGet(int? id) {
        if (id == null) {
            return Redirect("/");
        }

        Observation = _service.GetObservationDetails(id.Value);

        if (Observation == null) {
            return NotFound();
        }

        ObservationId = id.Value;

        // Get taxa for the dropdown.
        Taxons = _service.GetTaxons();
        
        // Get the AuthorTaxonId.
        AuthorTaxonId = Observation.AuthorTaxonId;

        return Page();
    }

    [BindProperty]
    public string Description { get; set; } = string.Empty;

    [BindProperty]
    public int ObservationId { get; set; }

    [BindProperty]
    public int SelectedTaxonId { get; set; }

    [BindProperty]
    public int? AuthorTaxonId { get; set; }

    public string? AuthorTaxonName {
        get {
            if (Observation?.AuthorTaxonId == null) {
                return null;
            }

            var taxon = Taxons.FirstOrDefault(
                t => t.TaxonId == Observation.AuthorTaxonId
            );

            return taxon?.VernacularName
                ?? taxon?.DwcTaxonId
                ?? "Unknown taxon";
        }
    }

    public bool IsObservationAuthor => User.Identity?.IsAuthenticated == true && User.Identity.Name == Observation?.Author;

    public IActionResult OnPostComment() {

        if (!ModelState.IsValid) {
            return OnGet(ObservationId);
        }

        _service.PostComment(User.Identity!.Name!, ObservationId, Description);

        return RedirectToPage(new { id = ObservationId });
    }

    public IActionResult OnPostProposal() {

        //a bit messy way to get rid of Description from ModelState.
        //But it's better than making Description nullable in my opinion.
        ModelState.Remove(nameof(Description));
        if (!ModelState.IsValid) {
            return OnGet(ObservationId);
        }

        _service.PostProposal(User.Identity!.Name!, ObservationId, SelectedTaxonId, string.Empty);

        return RedirectToPage(new { id = ObservationId });
    }

    // Handler method for the Author Taxon
    public IActionResult OnPostAuthorTaxon(int id) {
        if (User.Identity?.IsAuthenticated != true) {
            return Challenge();
        }

        Observation = _service.GetObservationDetails(id);

        if (Observation == null) {
            return NotFound();
        }

        if (!IsObservationAuthor) {
            return Forbid();
        }

        // Description belongs to the comment form.
        ModelState.Remove(nameof(Description));

        if (!ModelState.IsValid) {
            return BadRequest("Invalid taxon.");
        }

        if (AuthorTaxonId.HasValue &&
            !_service.GetTaxons().Any(t =>
                t.TaxonId == AuthorTaxonId.Value &&
                !string.IsNullOrWhiteSpace(t.VernacularName)
            )) {
            return BadRequest("Invalid taxon.");
        }

        var updated = _service.UpdateObservationTaxon(
            User.Identity!.Name!,
            id,
            AuthorTaxonId
        );

        if (!updated) {
            return Forbid();
        }

        return RedirectToPage(new { id });
    }
}