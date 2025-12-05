using System;
using System.Collections.Generic;
using System.Linq;
using System.Transactions;
using NerdDinner.Filters;
using NerdDinner.Models;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Authorization;

using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Authentication;


namespace NerdDinner.Controllers
{
    [Authorize]
    [InitializeSimpleMembership]
    public class AccountController : Controller
    {
        //
        // GET: /Account/Login

        [AllowAnonymous]
        public ActionResult Login(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        //
        // POST: /Account/Login

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginModel model, string returnUrl)
        {
            // TODO: WebSecurity.Login is not available in ASP.NET Core.
            // This needs to be replaced with SignInManager<TUser>.PasswordSignInAsync()
            // Configure UserManager and SignInManager in Startup.cs and inject them via constructor
            // Example: var result = await _signInManager.PasswordSignInAsync(model.UserName, model.Password, model.RememberMe, lockoutOnFailure: false);
            if (ModelState.IsValid /* && WebSecurity.Login(model.UserName, model.Password, persistCookie: model.RememberMe) */)
            {
                // Temporary: Always fail login until ASP.NET Core Identity is properly configured
                ModelState.AddModelError("", "Login functionality needs to be migrated to ASP.NET Core Identity.");
                return View(model);
            }

            // If we got this far, something failed, redisplay form
            ModelState.AddModelError("", "The user name or password provided is incorrect.");
            return View(model);
        }

        //
        // POST: /Account/LogOff

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LogOff()
        {
            // TODO: WebSecurity.Logout is not available in ASP.NET Core.
            // This needs to be replaced with SignInManager<TUser>.SignOutAsync()
            // Configure UserManager and SignInManager in Startup.cs and inject them via constructor
            // Example: await _signInManager.SignOutAsync();
            // WebSecurity.Logout();

            return RedirectToAction("Index", "Home");
        }

        //
        // GET: /Account/Register

        [AllowAnonymous]
        public ActionResult Register()
        {
            return View();
        }

        //
        // POST: /Account/Register

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult Register(RegisterModel model)
        {
            if (ModelState.IsValid)
            {
                // Attempt to register the user
                try
                {
                    // TODO: WebSecurity.CreateUserAndAccount and WebSecurity.Login are not available in ASP.NET Core.
                    // This needs to be replaced with UserManager<TUser>.CreateAsync() and SignInManager<TUser>.SignInAsync()
                    // Configure UserManager and SignInManager in Startup.cs and inject them via constructor
                    // Example:
                    // var user = new IdentityUser { UserName = model.UserName };
                    // var result = await _userManager.CreateAsync(user, model.Password);
                    // if (result.Succeeded) { await _signInManager.SignInAsync(user, isPersistent: false); }
                    // WebSecurity.CreateUserAndAccount(model.UserName, model.Password);
                    // WebSecurity.Login(model.UserName, model.Password);
                    ModelState.AddModelError("", "Registration functionality needs to be migrated to ASP.NET Core Identity.");
                    return View(model);
                }
                catch (Exception e)
                {
                    ModelState.AddModelError("", e.Message);
                }
            }

            // If we got this far, something failed, redisplay form
            return View(model);
        }

        //
        // POST: /Account/Disassociate

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Disassociate(string provider, string providerUserId)
        {
            // TODO: OAuthWebSecurity is not available in ASP.NET Core.
            // This needs to be replaced with ASP.NET Core's external authentication system.
            // Configure external authentication providers in Startup.cs and use SignInManager<TUser> methods
            string ownerAccount = null; // OAuthWebSecurity.GetUserName(provider, providerUserId);
            ManageMessageId? message = null;

            // Only disassociate the account if the currently logged in user is the owner
            if (ownerAccount == User.Identity.Name)
            {
                // Use a transaction to prevent the user from deleting their last login credential
using (var scope = new TransactionScope(TransactionScopeOption.Required, new TransactionOptions { IsolationLevel = IsolationLevel.Serializable }))
                {
                    // TODO: WebSecurity.GetUserId is not available in ASP.NET Core.
                    // This needs to be replaced with UserManager<TUser> methods
                    // Example: var user = await _userManager.FindByNameAsync(User.Identity.Name);
                    // bool hasLocalAccount = user != null && await _userManager.HasPasswordAsync(user);
                    bool hasLocalAccount = false; // OAuthWebSecurity.HasLocalAccount(WebSecurity.GetUserId(User.Identity.Name));
                    if (hasLocalAccount) // || OAuthWebSecurity.GetAccountsFromUserName(User.Identity.Name).Count > 1)
                    {
                        // OAuthWebSecurity.DeleteAccount(provider, providerUserId);
                        scope.Complete();
                        message = ManageMessageId.RemoveLoginSuccess;
                    }
                }
            }

            return RedirectToAction("Manage", new { Message = message });
        }

        //
        // GET: /Account/Manage

        public ActionResult Manage(ManageMessageId? message)
        {
            ViewBag.StatusMessage =
                message == ManageMessageId.ChangePasswordSuccess ? "Your password has been changed."
                : message == ManageMessageId.SetPasswordSuccess ? "Your password has been set."
                : message == ManageMessageId.RemoveLoginSuccess ? "The external login was removed."
                : "";
            // TODO: WebSecurity.GetUserId is not available in ASP.NET Core.
            // This needs to be replaced with UserManager<TUser> methods
            // Example: var user = await _userManager.FindByNameAsync(User.Identity.Name);
            // ViewBag.HasLocalPassword = user != null && await _userManager.HasPasswordAsync(user);
            ViewBag.HasLocalPassword = false; // OAuthWebSecurity.HasLocalAccount(WebSecurity.GetUserId(User.Identity.Name));
            ViewBag.ReturnUrl = Url.Action("Manage");
            return View();
        }

        //
        // POST: /Account/Manage

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Manage(LocalPasswordModel model)
        {
            // TODO: WebSecurity.GetUserId is not available in ASP.NET Core.
            // This needs to be replaced with UserManager<TUser> methods
            bool hasLocalAccount = false; // OAuthWebSecurity.HasLocalAccount(WebSecurity.GetUserId(User.Identity.Name));
            ViewBag.HasLocalPassword = hasLocalAccount;
            ViewBag.ReturnUrl = Url.Action("Manage");
            if (hasLocalAccount)
            {
                if (ModelState.IsValid)
                {
                    // ChangePassword will throw an exception rather than return false in certain failure scenarios.
                    bool changePasswordSucceeded;
                    try
                    {
                        // TODO: WebSecurity.ChangePassword is not available in ASP.NET Core.
                        // This needs to be replaced with UserManager<TUser>.ChangePasswordAsync()
                        // Example: var result = await _userManager.ChangePasswordAsync(user, model.OldPassword, model.NewPassword);
                        changePasswordSucceeded = false; // WebSecurity.ChangePassword(User.Identity.Name, model.OldPassword, model.NewPassword);
                    }
                    catch (Exception)
                    {
                        changePasswordSucceeded = false;
                    }

                    if (changePasswordSucceeded)
                    {
                        return RedirectToAction("Manage", new { Message = ManageMessageId.ChangePasswordSuccess });
                    }
                    else
                    {
                        ModelState.AddModelError("", "The current password is incorrect or the new password is invalid.");
                    }
                }
            }
            else
            {
                // User does not have a local password so remove any validation errors caused by a missing
                // OldPassword field
                ModelStateEntry state = ModelState["OldPassword"];
                if (state != null)
                {
                    state.Errors.Clear();
                }

                if (ModelState.IsValid)
                {
                    try
                    {
                        // TODO: WebSecurity.CreateAccount is not available in ASP.NET Core.
                        // This needs to be replaced with UserManager<TUser>.AddPasswordAsync()
                        // Example: var result = await _userManager.AddPasswordAsync(user, model.NewPassword);
                        // WebSecurity.CreateAccount(User.Identity.Name, model.NewPassword);
                        ModelState.AddModelError("", "Set password functionality needs to be migrated to ASP.NET Core Identity.");
                        return View(model);
                    }
                    catch (Exception)
                    {
                        ModelState.AddModelError("", String.Format("Unable to create local account. An account with the name \"{0}\" may already exist.", User.Identity.Name));
                    }
                }
            }

            // If we got this far, something failed, redisplay form
            return View(model);
        }

        //
        // POST: /Account/ExternalLogin

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult ExternalLogin(string provider, string returnUrl)
        {
            var redirectUrl = Url.Action("ExternalLoginCallback", new { ReturnUrl = returnUrl });
            var properties = new AuthenticationProperties { RedirectUri = redirectUrl };
            return Challenge(properties, provider);
        }

        //
        // GET: /Account/ExternalLoginCallback

        [AllowAnonymous]
        public ActionResult ExternalLoginCallback(string returnUrl)
        {
            // TODO: OAuthWebSecurity is not available in ASP.NET Core.
            // This needs to be replaced with ASP.NET Core's external authentication system.
            // Use HttpContext.AuthenticateAsync() to get external login info
            // Example: var info = await HttpContext.AuthenticateAsync(IdentityConstants.ExternalScheme);
            return RedirectToAction("ExternalLoginFailure");
            /*
            AuthenticationResult result = OAuthWebSecurity.VerifyAuthentication(Url.Action("ExternalLoginCallback", new { ReturnUrl = returnUrl }));
            if (!result.IsSuccessful)
            {
                return RedirectToAction("ExternalLoginFailure");
            }

            if (OAuthWebSecurity.Login(result.Provider, result.ProviderUserId, createPersistentCookie: false))
            {
                return RedirectToLocal(returnUrl);
            }

            if (User.Identity.IsAuthenticated)
            {
                // If the current user is logged in add the new account
                OAuthWebSecurity.CreateOrUpdateAccount(result.Provider, result.ProviderUserId, User.Identity.Name);
                return RedirectToLocal(returnUrl);
            }
            else
            {
                // User is new, ask for their desired membership name
                string loginData = OAuthWebSecurity.SerializeProviderUserId(result.Provider, result.ProviderUserId);
                ViewBag.ProviderDisplayName = OAuthWebSecurity.GetOAuthClientData(result.Provider).DisplayName;
                ViewBag.ReturnUrl = returnUrl;
                return View("ExternalLoginConfirmation", new RegisterExternalLoginModel { UserName = result.UserName, ExternalLoginData = loginData });
            }
            */
        }

        //
        // POST: /Account/ExternalLoginConfirmation

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult ExternalLoginConfirmation(RegisterExternalLoginModel model, string returnUrl)
        {
            // TODO: OAuthWebSecurity is not available in ASP.NET Core.
            // This needs to be replaced with ASP.NET Core's external authentication system.
            // Use SignInManager<TUser>.GetExternalLoginInfoAsync() and UserManager<TUser>.AddLoginAsync()
            return RedirectToAction("Manage");
            /*
            string provider = null;
            string providerUserId = null;

            if (User.Identity.IsAuthenticated || !OAuthWebSecurity.TryDeserializeProviderUserId(model.ExternalLoginData, out provider, out providerUserId))
            {
                return RedirectToAction("Manage");
            }

            if (ModelState.IsValid)
            {
                // Insert a new user into the database
using (UsersContext db = new UsersContext())
                {
                    UserProfile user = db.UserProfiles.FirstOrDefault(u => u.UserName.ToLower() == model.UserName.ToLower());
                    // Check if user already exists
                    if (user == null)
                    {
                        // Insert name into the profile table
                        db.UserProfiles.Add(new UserProfile { UserName = model.UserName });
                        db.SaveChanges();

                        OAuthWebSecurity.CreateOrUpdateAccount(provider, providerUserId, model.UserName);
                        OAuthWebSecurity.Login(provider, providerUserId, createPersistentCookie: false);

                        return RedirectToLocal(returnUrl);
                    }
                    else
                    {
                        ModelState.AddModelError("UserName", "User name already exists. Please enter a different user name.");
                    }
                }
            }

            ViewBag.ProviderDisplayName = OAuthWebSecurity.GetOAuthClientData(provider).DisplayName;
            ViewBag.ReturnUrl = returnUrl;
            return View(model);
            */
        }

        //
        // GET: /Account/ExternalLoginFailure

        [AllowAnonymous]
        public ActionResult ExternalLoginFailure()
        {
            return View();
        }

        [AllowAnonymous]
/* Added by CTA: This attribute is not available anymore. An alternative is using ViewComponents:
Sample:

public class SampleViewComponent : ViewComponent
    {
        private readonly InjectedService _injectedService;

        public SampleViewComponent (InjectedService injectedService)
        {
            _injectedService = injectedService;
        }


       public IViewComponentResult Invoke(int parameter)
        {
            var object = _injectedService.SampleFunction(parameter);
        // No name is specified, returns the view SampleView (same name as component)
            return View(object);
        }
    }

Then use this to call the view component from any view:

    @await Component.InvokeAsync("SampleView", new { parameter = ""})

https://docs.microsoft.com/en-us/aspnet/core/mvc/views/view-components?view=aspnetcore-3.1 */
        public ActionResult ExternalLoginsList(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            // TODO: OAuthWebSecurity is not available in ASP.NET Core.
            // This needs to be replaced with ASP.NET Core's authentication scheme providers
            return PartialView("_ExternalLoginsListPartial", new List<object>()); // OAuthWebSecurity.RegisteredClientData);
        }

/* Added by CTA: This attribute is not available anymore. An alternative is using ViewComponents:
Sample:

public class SampleViewComponent : ViewComponent
    {
        private readonly InjectedService _injectedService;

        public SampleViewComponent (InjectedService injectedService)
        {
            _injectedService = injectedService;
        }


       public IViewComponentResult Invoke(int parameter)
        {
            var object = _injectedService.SampleFunction(parameter);
        // No name is specified, returns the view SampleView (same name as component)
            return View(object);
        }
    }

Then use this to call the view component from any view:

    @await Component.InvokeAsync("SampleView", new { parameter = ""})

https://docs.microsoft.com/en-us/aspnet/core/mvc/views/view-components?view=aspnetcore-3.1 */
        public ActionResult RemoveExternalLogins()
        {
            // TODO: OAuthWebSecurity is not available in ASP.NET Core.
            // This needs to be replaced with UserManager<TUser>.GetLoginsAsync() to retrieve external logins
            List<ExternalLogin> externalLogins = new List<ExternalLogin>();
            /*
            ICollection<OAuthAccount> accounts = OAuthWebSecurity.GetAccountsFromUserName(User.Identity.Name);
            List<ExternalLogin> externalLogins = new List<ExternalLogin>();
            foreach (OAuthAccount account in accounts)
            {
                AuthenticationClientData clientData = OAuthWebSecurity.GetOAuthClientData(account.Provider);

                externalLogins.Add(new ExternalLogin
                {
                    Provider = account.Provider,
                    ProviderDisplayName = clientData.DisplayName,
                    ProviderUserId = account.ProviderUserId,
                });
            }
            */

            // TODO: WebSecurity.GetUserId is not available in ASP.NET Core.
            // This needs to be replaced with UserManager<TUser> methods
            ViewBag.ShowRemoveButton = externalLogins.Count > 1; // || OAuthWebSecurity.HasLocalAccount(WebSecurity.GetUserId(User.Identity.Name));
            return PartialView("_RemoveExternalLoginsPartial", externalLogins);
        }

        #region Helpers
        private ActionResult RedirectToLocal(string returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }

        public enum ManageMessageId
        {
            ChangePasswordSuccess,
            SetPasswordSuccess,
            RemoveLoginSuccess,
        }




        #endregion
    }
}
