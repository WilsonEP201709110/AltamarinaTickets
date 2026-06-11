using Altamarina.Models;
using System.Net;
using System.Text.Json;

namespace Altamarina.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionMiddleware(RequestDelegate next)=>_next = next;
        

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                context.Response.ContentType = "application/json";
                context.Response.StatusCode = 400;

                var response = new ErrorResponse
                {
                    Message = ex.Message,
                    Code = "BUSINESS_ERROR",
                    Details = null
                };

                await context.Response.WriteAsJsonAsync(response);
            }
        }


    }
}
