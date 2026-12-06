using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Bison.Infrastructure.DTOs;
using Bison.Infrastructure.Services;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace Bison.Razor.Pages;

public class UserTimelineModel : PageModel {
    private readonly IObservationService _service;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    public List<ObservationDTO>? Observations { get; set; }

    public UserTimelineModel(IObservationService service, UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager) {
        _service = service;
        _userManager = userManager;
        _signInManager = signInManager;
    }

    // this method gets called everytime a person sends a http get request
    // for now we just tell ASP.NET which page we are on. you do it by /?page=(page number)
    public ActionResult OnGet(string author, [FromQuery] int page = 1) {
        Observations = _service.GetObservationsFromAuthor(author, page);
        return Page();
    }

    //This method is for when user wishes to delete their account
    public async Task<IActionResult> OnPostForgetMeAsync(bool keepObservations) {
        //retrieve currently authenticated user
        var user = await _userManager.GetUserAsync(User);

        if (user == null) {
            return Unauthorized();
        }

        var userName = string.IsNullOrEmpty(user.Name) ? user.UserName : user.Name;
        if (string.IsNullOrEmpty(userName)) {
            return BadRequest();
        }

        //ensure that users can only delete themselves and not other users
        var routeName = HttpContext.GetRouteValue("author")?.ToString();
        if (routeName != userName) {
            return Forbid();
        }

        IdentityResult result;

        //soft deletion: preserves observations anonymously and mark account as deleted.
        if (keepObservations == true) {
            _service.AnonymizeObservations(userName);
            user.IsDeleted = true;
            result = await _userManager.UpdateAsync(user);

        } else {
            //hard deletion: user gets completely removed.
            _service.DeleteObservations(userName);

            result = await _userManager.DeleteAsync(user);
        }

        if (result.Succeeded == false) {
            return BadRequest();
        }

        //sign out user after successful account deletion.
        await _signInManager.SignOutAsync();
        return RedirectToPage("Public");
    }


    [BindProperty]

    public string description { get; set; }
    public ActionResult OnPost() {

        if (!ModelState.IsValid) {
            Observations = _service.GetObservations(1);
            return Page();
        }
        var name = User.FindFirst(ClaimTypes.GivenName)?.Value ?? User.Identity!.Name;
        _service.CreateObervation(name!, description, License);
        return RedirectToPage("Public");
    }

    [BindProperty]
    public string? License { get; set; }

    public IActionResult OnPostTogglePin(int id) {
        if (User.Identity?.Name == null) {
            return RedirectToPage();
        }

        _service.TogglePinnedObservation(
            User.Identity.Name,
            id
        );

        return RedirectToPage();
    }
}
