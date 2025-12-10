using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Text.Json;
using ProjectContratosApi.Common.Exceptions;
using ValidationException = ProjectContratosApi.Common.Exceptions.ValidationException;

namespace ProjectContratosApi.Common.Middleware
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (DatabaseException ex)
            {
                await HandleException(context, ex, HttpStatusCode.InternalServerError);
            }
            catch (BusinessException ex)
            {
                await HandleException(context, ex, HttpStatusCode.BadRequest);
            }
            catch (ValidationException ex) 
            {
                await HandleException(context, ex, HttpStatusCode.UnprocessableEntity);
            }
            catch (Exception ex)
            {
                await HandleException(context, ex, HttpStatusCode.InternalServerError);
            }
        }

        private async Task HandleException(HttpContext context, Exception ex, HttpStatusCode status)
        {
            _logger.LogError(ex, "Error inesperado");

            context.Response.StatusCode = (int)status;
            context.Response.ContentType = "application/json";

            var result = JsonSerializer.Serialize(new
            {
                error = ex.Message,
                status = (int)status
            });

            await context.Response.WriteAsync(result);
        }
    }
}
