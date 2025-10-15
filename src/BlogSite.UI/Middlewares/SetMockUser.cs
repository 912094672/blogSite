using BlogSite.Core.DbModel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Security.Principal;
using System.Threading.Tasks;

namespace BlogSite.UI.Middlewares
{
    // You may need to install the Microsoft.AspNetCore.Http.Abstractions package into your project
    public class SetMockUser
    {
        private readonly RequestDelegate _next;
        public SetMockUser(RequestDelegate next)
        {
            _next = next;
        }

        public Task Invoke(HttpContext httpContext)
        {
            if(httpContext.Request.Headers.TryGetValue("MockUser", out var value))
            {
                var user = new GenericPrincipal(new ClaimsIdentity(new GenericIdentity(value)) , null);
                httpContext.User = user;
            }
            return _next(httpContext);
        }
    }

    // Extension method used to add the middleware to the HTTP request pipeline.
    public static class SetMockUserExtensions
    {
        public static IApplicationBuilder UseSetMockUser(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<SetMockUser>();
        }
    }
}
