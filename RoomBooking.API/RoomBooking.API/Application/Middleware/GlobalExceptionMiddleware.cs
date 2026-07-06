using System.Text.Json;
using RoomBooking.API.Application.Common;

namespace RoomBooking.API.Application.Middleware;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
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
            _logger.LogError(exception, "Unhandled exception occurred.");

            var result = Result.Fail("An unexpected error occurred.", StatusCodes.Status500InternalServerError);
            context.Response.StatusCode = result.StatusCode;
            context.Response.ContentType = "application/json";

            await context.Response.WriteAsync(JsonSerializer.Serialize(new ApiResponse
            {
                IsSuccess = result.IsSuccess,
                Message = result.Message
            }));
        }
    }
}
