
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.DependencyInjection;
using System.Linq;
using System.Threading.Tasks;

namespace NerdDinner.ViewComponents
{
    public class ExternalLoginsListViewComponent : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync(string returnUrl)
        {
            var schemes = await HttpContext.RequestServices.GetRequiredService<IAuthenticationSchemeProvider>().GetAllSchemesAsync();
            var externalSchemes = schemes.Where(s => !string.IsNullOrEmpty(s.DisplayName)).ToList();
            ViewBag.ReturnUrl = returnUrl;
            return View("Default", externalSchemes);
        }
    }
}
