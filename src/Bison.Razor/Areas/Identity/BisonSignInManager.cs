namespace Bison.Razor.Areas.Identity;

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Authentication;

//Extends ASP.NET Identity's SignInManager to prevent users with deleted accounts from signing in.
public class BisonSignInManager : SignInManager<ApplicationUser> {

    //overrides default sign in validation check to check whether user's account has been marked with IsDeleted.
    public override async Task<bool> CanSignInAsync(ApplicationUser user) {
        if (user.IsDeleted == true) {
            return false;
        }

        //continue as normal with default sign-in validation
        return await base.CanSignInAsync(user);
    }

    //constructor with parameters that ASP.NET SignInManager expects
    public BisonSignInManager(UserManager<ApplicationUser> userManager,
    IHttpContextAccessor contextAccessor,
    IUserClaimsPrincipalFactory<ApplicationUser> claimsFactory,
    IOptions<IdentityOptions> optionsAccessor,
    ILogger<SignInManager<ApplicationUser>> logger,
    IAuthenticationSchemeProvider schemes,
    IUserConfirmation<ApplicationUser> confirmation)
    : base(userManager, contextAccessor, claimsFactory,
           optionsAccessor, logger, schemes, confirmation) { }





}

