
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NerdDinner.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;

namespace NerdDinner.ViewComponents
{
    public class RemoveExternalLoginsViewComponent : ViewComponent
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;

        public RemoveExternalLoginsViewComponent(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var user = await _userManager.GetUserAsync(HttpContext.User);
            if (user == null)
            {
                return View("_RemoveExternalLoginsPartial", new List<ExternalLogin>());
            }

            var userLogins = await _userManager.GetLoginsAsync(user);
            List<ExternalLogin> externalLogins = new List<ExternalLogin>();

            foreach (var login in userLogins)
            {
                externalLogins.Add(new ExternalLogin
                {
                    Provider = login.LoginProvider,
                    ProviderDisplayName = login.ProviderDisplayName,
                    ProviderUserId = login.ProviderKey,
                });
            }

            var hasPassword = await _userManager.HasPasswordAsync(user);
            ViewBag.ShowRemoveButton = externalLogins.Count > 1 || hasPassword;
            return View("_RemoveExternalLoginsPartial", externalLogins);
        }
    }
}
