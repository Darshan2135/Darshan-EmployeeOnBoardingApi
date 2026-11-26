using EmployeeManagementSequel.Controllers;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace EmployeeManagementSequel.GlobalExceptionHandler
{
    public class GlobalExceptionHandler
    {
        private readonly RequestDelegate requestDelegate;
        private readonly ILogger<GlobalExceptionHandler> logger;

        public GlobalExceptionHandler(RequestDelegate requestDelegate,ILogger<GlobalExceptionHandler> logger)
        {
            this.requestDelegate = requestDelegate;
            this.logger= logger;
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await requestDelegate(httpContext);
            }

            catch (InvalidOperationException ex)
            {
                logger.LogWarning("Duplicate employee detected: {Message}", ex.Message);

                httpContext.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                await httpContext.Response.WriteAsJsonAsync(
                    new
                    {
                        ErrorMessage = ex.Message
                    });
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);

                httpContext.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                await httpContext.Response.WriteAsJsonAsync(
                    new
                    {
                        ErrorMessage =
                            "Something went wrong."
                    });
            }
        }
    }
}
