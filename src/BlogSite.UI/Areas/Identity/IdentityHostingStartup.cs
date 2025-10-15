using Microsoft.AspNetCore.Hosting;

[assembly: HostingStartup(typeof(BlogSite.UI.Areas.Identity.IdentityHostingStartup))]
namespace BlogSite.UI.Areas.Identity
{
    public class IdentityHostingStartup : IHostingStartup
    {
        public void Configure(IWebHostBuilder builder)
        {
            builder.ConfigureServices((context, services) => {
            });
        }
    }
}