
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using System.Threading.Tasks;
using System.Linq;

namespace NerdDinner.ViewComponents
{
    public class ExternalLoginsListViewComponent : ViewComponent
    {
        private readonly IAuthenticationSchemeProvider _authenticationSchemeProvider;

        public ExternalLoginsListViewComponent(IAuthenticationSchemeProvider authenticationSchemeProvider)
        {
            _authenticationSchemeProvider = authenticationSchemeProvider;
        }

        public async Task<IViewComponentResult> InvokeAsync(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            var externalSchemes = await _authenticationSchemeProvider.GetAllSchemesAsync();
            var providers = externalSchemes
                .Where(x => x.DisplayName != null &&
                       x.Name != "Identity.Application" &&
                       x.Name != "Identity.External" &&
                       x.Name != "Identity.TwoFactorUserId" &&
                       x.Name != "Identity" &&
                       x.Name != "Cookies")
                .ToList();
            return View(providers);
        }
    }
}
