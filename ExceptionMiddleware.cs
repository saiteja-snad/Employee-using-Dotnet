using Dome4.Exceptions;
using System.Text.Json;

namespace Dome4.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleException(context, ex);
            }
        }

        private static async Task HandleException(
            HttpContext context,
            Exception exception)
        {
            context.Response.ContentType = "application/json";

            var response = new ErrorResponse
            {
                TimeStamp = DateTime.UtcNow
            };

            switch (exception)
            {
                case EmployeeNotFoundException:

                    response.StatusCode = StatusCodes.Status404NotFound;

                    response.Message = exception.Message;

                    break;

                case BadHttpRequestException:

                    response.StatusCode = StatusCodes.Status400BadRequest;

                    response.Message = exception.Message;

                    break;

                default:

                    response.StatusCode = StatusCodes.Status500InternalServerError;

                    response.Message = "An unexpected error occurred.";

                    break;
            }

            context.Response.StatusCode = response.StatusCode;

            await context.Response.WriteAsync(
                JsonSerializer.Serialize(response));
        }

    }
}
