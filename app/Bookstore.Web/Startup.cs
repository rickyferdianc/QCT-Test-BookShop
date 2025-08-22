using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Bookstore.Web
{
    public static class LoggingSetup
    {
        public static void ConfigureLogging()
        {
            // Implement logging configuration
        }
    }

    public class Startup
    {
        public void ConfigureServices(IServiceCollection services)
        {
            LoggingSetup.ConfigureLogging();

            // ConfigurationSetup.ConfigureConfiguration();
        }

        public void Configure(IApplicationBuilder app, IHostEnvironment env)
        {
            // DependencyInjectionSetup.ConfigureDependencyInjection(app);

            // AuthenticationConfig.ConfigureAuthentication(app);
        }
    }
}