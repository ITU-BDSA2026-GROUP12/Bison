using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Bison.Core.Model;
using Bison.Infrastructure.DTOs;
using Bison.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace Bison.Razor.Pages;

public class ObservationDetailsModel : PageModel
{
    private readonly IObservationService _service;

    private string? CurrentAuthorName => User.FindFirst(ClaimTypes.GivenName)?.Value ?? User.Identity?.Name;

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

        // Ensures the edit dropdown is the current selected one of a proposal.
        var ownProposal = Observation.Proposals.FirstOrDefault(p => p.Author == CurrentAuthorName);
        SelectedTaxonId = Taxons.FirstOrDefault(t => t.DwcTaxonId == ownProposal?.TaxonId)?.TaxonId;

        return Page();
    }

    [BindProperty]
    public string Description { get; set; } = string.Empty;

    [BindProperty]
    public int ObservationId { get; set; }

    [BindProperty]
    public int? SelectedTaxonId { get; set; }

    public bool HasPublicProposal => User.Identity?.IsAuthenticated == true && Observation?.Proposals.Any(p => p.Author == CurrentAuthorName) == true;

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

    public bool IsObservationAuthor => CurrentAuthorName != null && CurrentAuthorName == Observation?.Author;

    public IActionResult OnPostComment() {

        if (!ModelState.IsValid) {
            return OnGet(ObservationId);
        }

        var name = User.FindFirst(ClaimTypes.GivenName)?.Value ?? User.Identity!.Name;
        _service.PostComment(name!, ObservationId, Description);

        return RedirectToPage(new { id = ObservationId });
    }

    public IActionResult OnPostProposal(int id) {
        if (User.Identity?.IsAuthenticated != true) {
            return Challenge();
        }

        Observation = _service.GetObservationDetails(id);

        if (Observation == null) {
            return NotFound();
        }

        if (IsObservationAuthor) {
            return Forbid();
        }

        // Description belongs to the comment form.
        ModelState.Remove(nameof(Description));

        if (!ModelState.IsValid || !SelectedTaxonId.HasValue) {
            return BadRequest("Please select a taxon.");
        }

        if (!_service.GetTaxons().Any(t =>
            t.TaxonId == SelectedTaxonId.Value &&
            !string.IsNullOrWhiteSpace(t.VernacularName)
        )) {
            return BadRequest("Invalid taxon.");
        }

        _service.PostProposal(CurrentAuthorName!, id, SelectedTaxonId.Value, string.Empty);

        return RedirectToPage(new { id });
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
            CurrentAuthorName!,
            id,
            AuthorTaxonId
        );

        if (!updated) {
            return Forbid();
        }

        return RedirectToPage(new { id });
    }

    // Method used to determined the most porposed taxon on a post.
    public List<string> MostProposedTaxa {
        get {
            if (Observation == null) {
                return new List<string>();
            }

            var proposalCounts = Observation.Proposals
                .GroupBy(p => p.TaxonId)
                .Select(group => new {
                    TaxonId = group.Key,
                    Count = group.Count()
                })
                .ToList();

            int highestCount = proposalCounts
                .Select(p => p.Count)
                .DefaultIfEmpty(0)
                .Max();

            // At least two users must propose the same taxon for there to be a consensus.
            if (highestCount < 2) {
                return new List<string>();
            }

            var winningTaxonIds = proposalCounts
                .Where(p => p.Count == highestCount)
                .Select(p => p.TaxonId)
                .ToList();

            return Taxons
                .Where(t => winningTaxonIds.Contains(t.DwcTaxonId))
                .Select(t => t.VernacularName ?? t.DwcTaxonId)
                .ToList();
        }
    }
}