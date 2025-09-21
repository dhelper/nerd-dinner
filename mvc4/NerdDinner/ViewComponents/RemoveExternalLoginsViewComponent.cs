
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using NerdDinner.Models;

namespace NerdDinner.ViewComponents
{
    public class RemoveExternalLoginsViewComponent : ViewComponent
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;

        public RemoveExternalLoginsViewComponent(
            UserManager<IdentityUser> userManager,
            SignInManager<IdentityUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var user = await _userManager.GetUserAsync(HttpContext.User as ClaimsPrincipal);
            if (user == null)
            {
                return View("_RemoveExternalLoginsPartial", new List<ExternalLogin>());
            }

            var logins = await _userManager.GetLoginsAsync(user);
            List<ExternalLogin> externalLogins = logins.Select(login => new ExternalLogin
            {
                Provider = login.LoginProvider,
                ProviderDisplayName = login.LoginProvider,
                ProviderUserId = login.ProviderKey,
            }).ToList();

            var hasPassword = await _userManager.HasPasswordAsync(user);
            ViewBag.ShowRemoveButton = externalLogins.Count > 1 || hasPassword;
            return View("_RemoveExternalLoginsPartial", externalLogins);
        }
    }
}
