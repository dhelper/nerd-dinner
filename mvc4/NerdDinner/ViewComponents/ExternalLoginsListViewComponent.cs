
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using System.Threading.Tasks;
using System.Linq;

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
            return View(externalSchemes);
        }
    }
}
