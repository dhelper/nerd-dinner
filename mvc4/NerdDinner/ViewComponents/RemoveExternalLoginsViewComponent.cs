
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using NerdDinner.Models;

namespace NerdDinner.ViewComponents
{
    public class RemoveExternalLoginsViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            // TODO: This ViewComponent requires migration to ASP.NET Core Identity with external login providers
            // The DotNetOpenAuth, WebMatrix.WebData, and OAuthWebSecurity classes are not available in .NET 8.0
            // and must be replaced with ASP.NET Core Identity external authentication implementation
            List<ExternalLogin> externalLogins = new List<ExternalLogin>();
            ViewBag.ShowRemoveButton = false;
            return View("_RemoveExternalLoginsPartial", externalLogins);
        }
    }
}
