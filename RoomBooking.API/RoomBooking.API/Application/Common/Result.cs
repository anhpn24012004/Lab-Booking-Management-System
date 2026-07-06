namespace RoomBooking.API.Application.Common;

public class Result
{
    protected Result(bool isSuccess, string? message, int statusCode)
    {
        IsSuccess = isSuccess;
        Message = message;
        StatusCode = statusCode;
    }

    public bool IsSuccess { get; }

    public string? Message { get; }

    public int StatusCode { get; }

    public static Result Success(string? message = null, int statusCode = StatusCodes.Status200OK)
    {
        return new Result(true, message, statusCode);
    }

    public static Result Failure(string message, int statusCode)
    {
        return new Result(false, message, statusCode);
    }

    public static Result Fail(string message, int statusCode)
    {
        return Failure(message, statusCode);
    }
}

public class Result<T> : Result
{
    private Result(bool isSuccess, T? data, string? message, int statusCode)
        : base(isSuccess, message, statusCode)
    {
        Data = data;
    }

    public T? Data { get; }

    public static Result<T> Success(T data, string? message = null, int statusCode = StatusCodes.Status200OK)
    {
        return new Result<T>(true, data, message, statusCode);
    }

    public new static Result<T> Failure(string message, int statusCode)
    {
        return new Result<T>(false, default, message, statusCode);
    }

    public new static Result<T> Fail(string message, int statusCode)
    {
        return Failure(message, statusCode);
    }
}
