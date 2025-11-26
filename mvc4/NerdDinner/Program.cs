
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NerdDinner;

namespace NerdDinner
{

    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add connection strings from Web.config to configuration
            builder.Configuration.AddInMemoryCollection(new Dictionary<string, string>
            {
                ["ConnectionStrings:DefaultConnection"] = "Data Source=(LocalDb)\\v11.0;Initial Catalog=aspnet-NerdDinner-20120906143403;Integrated Security=SSPI;AttachDBFilename=|DataDirectory|\\aspnet-NerdDinner-20120906143403.mdf",
                ["ConnectionStrings:NerdDinnerContext"] = "Data Source=(localdb)\\v11.0; Initial Catalog=NerdDinnerContext-20120906143708; Integrated Security=True; MultipleActiveResultSets=True; AttachDbFilename=|DataDirectory|NerdDinnerContext-20120906143708.mdf"
            });

            // Add services to the container.
            var startup = new Startup(builder.Configuration);
            startup.ConfigureServices(builder.Services);

            // Register model binder provider
            builder.Services.Configure<Microsoft.AspNetCore.Mvc.MvcOptions>(options =>
            {
                options.ModelBinderProviders.Insert(0, new EFModelBinderProvider());
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            startup.Configure(app, app.Environment);

            // Set application version
            Version version = Assembly.GetExecutingAssembly().GetName().Version;
            app.Use(async (context, next) =>
            {
                context.Items["Version"] = string.Format("{0}.{1}", version.Major, version.Minor);
                await next();
            });

            app.Run();
        }
    }


}