using System.Text.Json;
using TaFortin.Application.Common.Exceptions;

namespace TaFortin.Api.Middlewares
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception exception)
            {
                await HandleExceptionAsync(context, exception);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            var (statusCode, body) = exception switch
            {
                ValidationException validationException => (
                    StatusCodes.Status400BadRequest,
                    (object)new
                    {
                        title = "Um ou mais erros de validação ocorreram.",
                        status = StatusCodes.Status400BadRequest,
                        errors = validationException.Errors
                    }),

                NotFoundException notFoundException => (
                    StatusCodes.Status404NotFound,
                    (object)new
                    {
                        title = notFoundException.Message,
                        status = StatusCodes.Status404NotFound
                    }),

                UnauthorizedException unauthorizedException => (
                    StatusCodes.Status401Unauthorized,
                    (object)new
                    {
                        title = unauthorizedException.Message,
                        status = StatusCodes.Status401Unauthorized
                    }),

                ExternalServiceException externalServiceException => (
                    StatusCodes.Status503ServiceUnavailable,
                    (object)new
                    {
                        title = externalServiceException.Message,
                        status = StatusCodes.Status503ServiceUnavailable
                    }),

                _ => (
                    StatusCodes.Status500InternalServerError,
                    (object)new
                    {
                        title = "Ocorreu um erro interno no servidor.",
                        status = StatusCodes.Status500InternalServerError
                    })
            };

            if (statusCode == StatusCodes.Status500InternalServerError)
            {
                _logger.LogError(exception, "Erro não tratado.");
            }

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = statusCode;
            await context.Response.WriteAsync(JsonSerializer.Serialize(body));
        }
    }
}
