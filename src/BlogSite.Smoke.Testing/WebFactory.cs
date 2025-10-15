using Microsoft.AspNetCore.Mvc.Testing;
using BlogSite.UI;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using BlogSite.Core.DbModel;
using Microsoft.EntityFrameworkCore;

namespace BlogSite.Smoke.Testing
{
    public class WebFactory: WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            base.ConfigureWebHost(builder);
            builder.ConfigureTestServices(service =>
            {
                service.AddDbContext<ApplicationDbContext>(opt =>
                {
                    opt.UseInMemoryDatabase("myblog");
                });
            });
        }
                
    }
}
