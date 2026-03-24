namespace PubgStatsApp.Models;

public sealed class ApiResult<T>
{
    private ApiResult(bool isSuccess, int statusCode, T? value, string? errorMessage)
    {
        IsSuccess = isSuccess;
        StatusCode = statusCode;
        Value = value;
        ErrorMessage = errorMessage;
    }

    public bool IsSuccess { get; }

    public int StatusCode { get; }

    public T? Value { get; }

    public string? ErrorMessage { get; }

    public static ApiResult<T> Success(T value) => new(true, StatusCodes.Status200OK, value, null);

    public static ApiResult<T> Failure(int statusCode, string errorMessage) => new(false, statusCode, default, errorMessage);
}
