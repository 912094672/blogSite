using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;
using Microsoft.AspNetCore.Http;
using System.Drawing.Imaging;
using System.Text;
using System.Threading.Tasks;

namespace BlogSite.UI.Middlewares
{
    public class ApiAuthorizationMiddlerwareResultHandler : IAuthorizationMiddlewareResultHandler
    {
        AuthorizationMiddlewareResultHandler defaultHandler = new();
        public async Task HandleAsync(RequestDelegate next, HttpContext context, AuthorizationPolicy policy, PolicyAuthorizationResult authorizeResult)
        {
            if(authorizeResult.Challenged && IsApiPort(context))
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                await context.Response.Body.WriteAsync(Encoding.UTF8.GetBytes("{code:403,msg:\"unauthorized\"}"));
                return;
            }
            await defaultHandler.HandleAsync(next, context,policy,authorizeResult);
        }

        bool IsApiPort(HttpContext context)
        {
            return context.Request.Path.ToString().StartsWith("/api");
        }
    }
}
