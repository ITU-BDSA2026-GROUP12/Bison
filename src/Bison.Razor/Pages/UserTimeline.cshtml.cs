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
        var user = await _userManager.GetUserAsync(User);

        if (user == null) {
            return Unauthorized();
        }

        var userName = GetUserName(user);

        if (userName == null) {
            return BadRequest();
        }

        if (!IsOwnTimeline(userName)) {
            return Forbid();
        }

        var result = await DeleteUserAsync(user, userName, keepObservations);

        if (!result.Succeeded) {
            return BadRequest();
        }

        await _signInManager.SignOutAsync();

        return RedirectToPage("Public");
    }

    public IActionResult OnPostTogglePin(int id) {
        var name = GetCurrentUserName();

        if (User.Identity?.IsAuthenticated != true || name == null) {
            return RedirectToPage();
        }

        _service.TogglePinnedObservation(
            name,
            id
        );

        return RedirectToPage();
    }

    private string? GetCurrentUserName() {
    if (User.Identity?.IsAuthenticated != true) {
        return null;
    }

    return User.FindFirst(ClaimTypes.GivenName)?.Value
        ?? User.Identity.Name;
    }

    private async Task<IdentityResult> DeleteUserAsync(
        ApplicationUser user,
        string userName,
        bool keepObservations
    ) {
        if (keepObservations) {
            _service.AnonymizeObservations(userName);
            user.IsDeleted = true;

            return await _userManager.UpdateAsync(user);
        }

        _service.DeleteObservations(userName);

        return await _userManager.DeleteAsync(user);
    }

    private static string? GetUserName(ApplicationUser user) {
    if (!string.IsNullOrEmpty(user.Name)) {
        return user.Name;
    }

    return string.IsNullOrEmpty(user.UserName)
        ? null
        : user.UserName;
    }

    private bool IsOwnTimeline(string userName) {
        var routeName = HttpContext.GetRouteValue("author")?.ToString();

        return routeName == userName;
    }
}
