using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Bison.Infrastructure.DTOs;
using Bison.Infrastructure.Services;
using Bison.Core.Model;
using System.Security.Claims;

namespace Bison.Razor.Pages;

public class AboutMe : PageModel {
    private readonly IObservationService _service;
    public AuthorDTO? Author { get; set; }
    public List<ObservationDTO>? Observations { get; set; }
    public List<CommentDTO>? Comments { get; set; }
    public List<ProposalDTO>? Proposals { get; set; }
    public List<Taxon> Taxons { get; set; } = new();

    public AboutMe(IObservationService service) {
        _service = service;
    }

    public ActionResult OnGet(int page = 1) {
        var name = User.FindFirst(ClaimTypes.GivenName)?.Value ?? User.Identity!.Name;
        Author = _service.GetAuthor(name!);
        Observations = _service.GetObservationsFromAuthor(name!, page);
        Comments = _service.GetCommentsByAuthor(name!);
        Proposals = _service.GetProposalsByAuthor(name!);
        Taxons = _service.GetTaxons();
        
        return Page();
    }
}
