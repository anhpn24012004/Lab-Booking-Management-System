using Microsoft.AspNetCore.Mvc;

namespace RoomBooking.API.Application.Common;

public static class ResultExtensions
{
    public static IActionResult ToActionResult(this Result result, ControllerBase controller)
    {
        var body = new ApiResponse
        {
            IsSuccess = result.IsSuccess,
            Message = result.Message
        };

        return controller.StatusCode(result.StatusCode, body);
    }

    public static IActionResult ToActionResult<T>(this Result<T> result, ControllerBase controller)
    {
        var body = new ApiResponse<T>
        {
            IsSuccess = result.IsSuccess,
            Message = result.Message,
            Data = result.Data
        };

        return controller.StatusCode(result.StatusCode, body);
    }
}

public class ApiResponse
{
    public bool IsSuccess { get; set; }

    public string? Message { get; set; }
}

public class ApiResponse<T> : ApiResponse
{
    public T? Data { get; set; }
}
