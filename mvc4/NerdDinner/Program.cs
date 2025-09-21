
    using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Reflection;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using System.Data.Entity;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.Primitives;

    namespace NerdDinner
    {
        public class Program
        {
            public static void Main(string[] args)
            {
                var builder = WebApplication.CreateBuilder(args);

                // Add connection strings from Web.config
                builder.Configuration.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
                builder.Configuration.AddEnvironmentVariables();

                // Store configuration in static ConfigurationManager
                ConfigurationManager.Configuration = builder.Configuration;

                // Add services to the container (formerly ConfigureServices)
                builder.Services.AddControllersWithViews(options => {
                    // Add filters directly (replacing FilterConfig.RegisterGlobalFilters)
                    options.Filters.Add(new Microsoft.AspNetCore.Mvc.TypeFilterAttribute(typeof(Microsoft.AspNetCore.Mvc.ViewFeatures.SaveTempDataAttribute)));
                });

                // Register areas
                builder.Services.AddMvc()
                    .AddMvcOptions(options => {
                        // Add model binder providers
                        options.ModelBinderProviders.Add(new EFModelBinderProvider());
                    });

                // Configure Entity Framework
                var defaultConnection = builder.Configuration.GetConnectionString("DefaultConnection");
                var nerdDinnerConnection = builder.Configuration.GetConnectionString("NerdDinnerContext");

                // Configure authentication with cookie scheme (replacing Forms authentication)
                builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                    .AddCookie(options => {
                        options.LoginPath = "/Account/Login";
                        options.ExpireTimeSpan = TimeSpan.FromMinutes(2880); // Matching the timeout from Web.config
                    });

                // Configure external authentication providers
                builder.Services.AddAuthentication()
                    .AddGoogle(options => {
                        options.ClientId = builder.Configuration["Authentication:Google:ClientId"] ?? "";
                        options.ClientSecret = builder.Configuration["Authentication:Google:ClientSecret"] ?? "";
                    })
                    .AddFacebook(options => {
                        options.AppId = builder.Configuration["Authentication:Facebook:AppId"] ?? "";
                        options.AppSecret = builder.Configuration["Authentication:Facebook:AppSecret"] ?? "";
                    })
                    .AddTwitter(options => {
                        options.ConsumerKey = builder.Configuration["Authentication:Twitter:ConsumerKey"] ?? "";
                        options.ConsumerSecret = builder.Configuration["Authentication:Twitter:ConsumerSecret"] ?? "";
                    })
                    .AddMicrosoftAccount(options => {
                        options.ClientId = builder.Configuration["Authentication:Microsoft:ClientId"] ?? "";
                        options.ClientSecret = builder.Configuration["Authentication:Microsoft:ClientSecret"] ?? "";
                    });

                // Add WebAPI configuration
                builder.Services.AddControllers();

                // Glimpse is not compatible with ASP.NET Core

                var app = builder.Build();

                // Configure the HTTP request pipeline (formerly Configure method)
                if (app.Environment.IsDevelopment())
                {
                    app.UseDeveloperExceptionPage();
                }
                else
                {
                    app.UseExceptionHandler("/Home/Error");
                    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                    app.UseHsts();
                }

                app.UseHttpsRedirection();
                app.UseStaticFiles();

                // Register bundles - removed BundleConfig as it's not compatible with ASP.NET Core

                // Glimpse middleware removed as it's not compatible with ASP.NET Core

                app.UseRouting();

                app.UseAuthentication();
                app.UseAuthorization();

                app.UseEndpoints(endpoints => {
                    // Register routes
                    endpoints.MapControllerRoute(
                        name: "default",
                        pattern: "{controller=Home}/{action=Index}/{id?}");

                    // Register areas
                    endpoints.MapAreaControllerRoute(
                        name: "areas",
                        areaName: "{area}",
                        pattern: "{area}/{controller=Home}/{action=Index}/{id?}");

                    endpoints.MapControllers(); // For WebAPI
                });

                // Store application version
                Version version = Assembly.GetExecutingAssembly().GetName().Version;
                var appState = app.Services.GetRequiredService<ApplicationState>();
                appState.Set("Version", string.Format("{0}.{1}", version.Major, version.Minor));

                // Set additional app settings from Web.config
                if (builder.Configuration["BingMapsKey"] != null)
                {
                    appState.Set("BingMapsKey", builder.Configuration["BingMapsKey"]);
                }

                if (builder.Configuration["ipInfoDbKey"] != null)
                {
                    appState.Set("ipInfoDbKey", builder.Configuration["ipInfoDbKey"]);
                }

                app.Run();
            }
        }

        public class ConfigurationManager
        {
            public static IConfiguration Configuration { get; set; }
        }

        // Application state service to replace HttpApplication.Properties
        public class ApplicationState
        {
            private readonly Dictionary<string, object> _items = new Dictionary<string, object>();

            public void Set(string key, object value)
            {
                _items[key] = value;
            }

            public object Get(string key)
            {
                return _items.TryGetValue(key, out var value) ? value : null;
            }

            public T Get<T>(string key)
            {
                if (_items.TryGetValue(key, out var value) && value is T typedValue)
                {
                    return typedValue;
                }
                return default;
            }
        }
    }
