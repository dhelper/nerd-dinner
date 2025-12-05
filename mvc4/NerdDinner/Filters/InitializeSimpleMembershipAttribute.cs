using System;
using System.Threading;
using NerdDinner.Models;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Mvc.Filters;


namespace NerdDinner.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
    public sealed class InitializeSimpleMembershipAttribute : ActionFilterAttribute
    {
        private static SimpleMembershipInitializer _initializer;
        private static object _initializerLock = new object();
        private static bool _isInitialized;

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            // Note: ASP.NET Simple Membership has been replaced by ASP.NET Core Identity.
            // This initialization logic should be migrated to use ASP.NET Core Identity
// and configured in Program.cs or Startup.cs instead of using an action filter.
            // For now, this is a no-op to maintain compatibility during migration.
            LazyInitializer.EnsureInitialized(ref _initializer, ref _isInitialized, ref _initializerLock);
        }

        private class SimpleMembershipInitializer
        {
            public SimpleMembershipInitializer()
            {
                // TODO: Migrate to ASP.NET Core Identity configuration
                // The legacy SimpleMembership initialization has been removed as it's not compatible with .NET 8.0
                // Configure ASP.NET Core Identity in Program.cs with services.AddIdentity<TUser, TRole>()
            }
        }
    }
}
