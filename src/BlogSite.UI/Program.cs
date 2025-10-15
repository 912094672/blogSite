using Lamar.Microsoft.DependencyInjection;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using BlogSite.Api;
using System.Net;
using Microsoft.AspNetCore.Mvc.Formatters;
using log4net;
using Microsoft.Extensions.Logging;
using BlogSite.WxApi.Controllers;
using Microsoft.AspNetCore.Mvc.Razor.RuntimeCompilation;
using Microsoft.Extensions.FileProviders;

namespace BlogSite.UI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            CreateHostBuilder(args).Build().Run();
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)

            .UseLamar()
                .ConfigureWebHostDefaults(webBuilder =>
                {

                    webBuilder.UseKestrel();
                    webBuilder.UseStartup<Startup>();
                    webBuilder.ConfigureServices(services =>
                    {
                        services.AddControllersWithViews()
                        .AddApplicationPart(typeof(LoginController).Assembly)
                        .AddRazorRuntimeCompilation();
                        services.Configure<MvcRazorRuntimeCompilationOptions>(opt =>
                        {
                            opt.FileProviders.Add(new EmbeddedFileProvider(typeof(LoginController).Assembly));
                        });
                        services.AddControllers()
                        .AddApplicationPart(typeof(UserController).Assembly);
                        services.AddRazorPages();
                    });

                })
            .ConfigureLogging(config =>
            {
                var opt = new Log4NetProviderOptions();
                config.AddLog4Net("log4net.config");
            })
            ;
    }
}
