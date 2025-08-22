
    using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System.Data.Entity;
using Microsoft.AspNetCore.Mvc.NewtonsoftJson;

    namespace Bookstore
    {
        public class Program
        {
            public static void Main(string[] args)
            {
                var builder = WebApplication.CreateBuilder(args);

                // Add connection string from Web.config
                builder.Configuration.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
                builder.Configuration.AddEnvironmentVariables();

                // Store configuration in static ConfigurationManager
                ConfigurationManager.Configuration = builder.Configuration;

                // Add services to the container (formerly ConfigureServices)
                builder.Services.AddControllersWithViews()
                    .AddNewtonsoftJson(options =>
                    {
                        options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
                    });

                // Client validation settings (from Web.config)
                builder.Services.AddMvc()
                    .AddMvcOptions(options => {
                        // Add filters equivalent to FilterConfig.RegisterGlobalFilters
                    });

                // Add logging
                builder.Logging.ClearProviders();
                builder.Logging.AddConsole();
                builder.Logging.AddDebug();

                // Add services configuration from Web.config appSettings
                builder.Services.Configure<AppSettings>(builder.Configuration.GetSection("AppSettings"));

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

                // Equivalent to BundleConfig.RegisterBundles
                // In ASP.NET Core, bundling and minification is handled differently
                // through tools like WebOptimizer or client-side bundlers

                app.UseRouting();

                app.UseAuthorization();

                // Equivalent to RouteConfig.RegisterRoutes
                app.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");

                // Add area routes if needed
                app.MapControllerRoute(
                    name: "areas",
                    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

                // Global error handling
                app.Use(async (context, next) =>
                {
                    try
                    {
                        await next(context);
                    }
                    catch (Exception ex)
                    {
                        var logger = context.RequestServices.GetService<ILogger<Program>>();
                        logger?.LogError(ex, "Unhandled exception");
                        throw;
                    }
                });

                app.Run();
            }
        }

        public class ConfigurationManager
        {
            public static IConfiguration Configuration { get; set; }
        }

        public class AppSettings
        {
            public string Environment { get; set; }
            public string ServicesAuthentication { get; set; }
            public string ServicesDatabase { get; set; }
            public string ServicesFileService { get; set; }
            public string ServicesImageValidationService { get; set; }
            public string ServicesLoggingService { get; set; }
            public CognitoSettings AuthenticationCognito { get; set; }
            public FileSettings Files { get; set; }

            public class CognitoSettings
            {
                public string LocalClientId { get; set; }
                public string AppRunnerClientId { get; set; }
                public string MetadataAddress { get; set; }
                public string CognitoDomain { get; set; }
            }

            public class FileSettings
            {
                public string BucketName { get; set; }
                public string CloudFrontDomain { get; set; }
            }
        }
    }