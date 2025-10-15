using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using System.Text;

namespace BlogSite.UI.Middlewares
{
    public class HandleApiException : IMiddleware
    {
        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            

            try
            {
                await next(context);
            }
            catch(Exception ex)
            {
                if (IsApi(context))
                {
                    OnException(context, ex);
                }
                else
                    throw;

            }
        }

        public async void OnException(HttpContext context, Exception exception)
        {
            var response = context.Response;
            response.Clear();
            response.StatusCode = StatusCodes.Status500InternalServerError;
            if (exception.GetType().IsAssignableFrom(typeof(UnauthorizedAccessException)))
            {

                response.StatusCode = StatusCodes.Status403Forbidden;
            }
            string responseString = $$"""{code:{{response.StatusCode}} ,msg:"{{exception.Message}}"}""";
            
            await response.BodyWriter.WriteAsync(Encoding.UTF8.GetBytes(responseString));
        }

        bool IsApi(HttpContext context)
        {
            if (context.Request.Path.StartsWithSegments("/api"))
                return true;
            if (context.Request.Path.StartsWithSegments("/wxapi"))
                return true;
            return false;
        }
    }
}
