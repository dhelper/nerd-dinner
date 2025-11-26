
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;

namespace NerdDinner.ViewComponents
{
    public class ExternalLoginsListViewComponent : ViewComponent
    {
        private readonly IAuthenticationSchemeProvider _schemeProvider;

        public ExternalLoginsListViewComponent(IAuthenticationSchemeProvider schemeProvider)
        {
            _schemeProvider = schemeProvider;
        }

        public async Task<IViewComponentResult> InvokeAsync(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            var schemes = await _schemeProvider.GetAllSchemesAsync();
            var externalSchemes = schemes.Where(s => !string.IsNullOrEmpty(s.DisplayName)).ToList();
            return View("_ExternalLoginsListPartial", externalSchemes);
        }
    }
}
