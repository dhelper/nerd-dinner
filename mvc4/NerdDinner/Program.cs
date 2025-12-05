
    using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Binders;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

    namespace NerdDinner
    {
        public class Program
        {
            public static void Main(string[] args)
            {
                var builder = WebApplication.CreateBuilder(args);

                // Store configuration in static ConfigurationManager
                ConfigurationManager.Configuration = builder.Configuration;

                // Configure connection strings
                var defaultConnection = builder.Configuration.GetConnectionString("DefaultConnection");
                var nerdDinnerConnection = builder.Configuration.GetConnectionString("NerdDinnerContext");

                // Add services to the container (formerly ConfigureServices)
                // Configure authentication
                builder.Services.AddAuthentication(Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationDefaults.AuthenticationScheme)
                    .AddCookie(options =>
                    {
                        options.LoginPath = "/Account/Login";
                        options.ExpireTimeSpan = TimeSpan.FromMinutes(2880);
                        options.SlidingExpiration = true;
                    });

                builder.Services.AddControllersWithViews(options =>
                {
                    // Register global filters here if needed
                    // Example: options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
                }).AddRazorRuntimeCompilation();

                // Register Web API services
                builder.Services.AddControllers();

                // Register EFModelBinderProvider
                builder.Services.AddMvc(options =>
                {
                    options.ModelBinderProviders.Insert(0, new EFModelBinderProvider());
                });

                // Store application version
                Version version = Assembly.GetExecutingAssembly().GetName().Version;
                ApplicationState.Version = string.Format("{0}.{1}", version.Major, version.Minor);

                //Added Services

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

                //Added Middleware

                app.UseRouting();

                app.UseAuthentication();

                app.UseAuthorization();

                app.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");

                // Map Web API routes
                app.MapControllers();

                app.Run();
            }
        }

        public class ConfigurationManager
        {
            public static IConfiguration Configuration { get; set; }
        }

        public class ApplicationState
        {
            public static string Version { get; set; }
        }
    }
