using BlogSite.Core.DbModel;
using BlogSite.Core.Security;
using BlogSite.Core.Services;
using BlogSite.UI.Middlewares;
using BlogSite.WxApi;
using Lamar;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;


namespace BlogSite.UI
{
    public partial class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureContainer(ServiceRegistry services)
        {
            services.AddDbContext<ApplicationDbContext>(options =>
            {
                //OptimizeDbContext(options);
                options.UseSqlServer(
                    Configuration.GetConnectionString("DefaultConnection"),b => b.MigrationsAssembly("BlogSite.UI"));
            });
            services.AddDatabaseDeveloperPageExceptionFilter();

            services.AddDefaultIdentity<IdentityUser>(options => { options.SignIn.RequireConfirmedAccount = false;
            
            })
                .AddEntityFrameworkStores<ApplicationDbContext>();
            services.Scan(cfg =>
            {
                cfg.AssemblyContainingType<IUserInfoService>();
                cfg.AssemblyContainingType<Registry>();
                cfg.WithDefaultConventions();
                cfg.SingleImplementationsOfInterface();
                cfg.LookForRegistries();
            });

            services.AddAuthentication()
            .AddOpenIdConnect(cfg =>
            {
                cfg.ClientId = "a2eb5c80-ab7e-4b63-9026-c00de34df8b0";
                cfg.ClientSecret = "nB-8Q~2GU4EUlft5rJ_pXlRAnFQWwIBpmJuincD3";
                cfg.Authority = "https://login.microsoftonline.com/organizations/v2.0";
                cfg.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
                {
                    ValidateIssuer = false,
                    ValidAudience = "a2eb5c80-ab7e-4b63-9026-c00de34df8b0"
                };

            });

            
            services.AddSingleton<IAuthorizationMiddlewareResultHandler, ApiAuthorizationMiddlerwareResultHandler>();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, ILoggerFactory loggerFactory)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseMigrationsEndPoint();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }
            
            app.UseStaticFiles();

            app.UseMiddleware<HandleApiException>();
            

            app.UseRouting();

            app.UseAuthentication();
            if (!env.IsProduction())
               app.UseSetMockUser();
            app.UseAuthorization();



            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");
                endpoints.MapRazorPages();
            });
        }
    }
}
