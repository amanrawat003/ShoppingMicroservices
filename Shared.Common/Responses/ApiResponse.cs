using Microsoft.AspNetCore.Http;

namespace Shared.Common.Responses;

public class ApiResponse<T>
{
    public bool Success { get; set; }

    public string Message { get; set; } = string.Empty;

    public int StatusCode { get; set; }

    public T? Data { get; set; }

    public List<string> Errors { get; set; } = new();
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    public ApiResponse()
    {
    }

    public ApiResponse(
    bool success,
    string message,
    T? data,
    int statusCode)
    {
        Success = success;
        Message = message;
        Data = data;
        StatusCode = statusCode;
    }

    public static ApiResponse<T> SuccessResponse(
     T data,
     string message = "Success")
    {
        return new ApiResponse<T>(
            true,
            message,
            data,
            StatusCodes.Status200OK);
    }

    public static ApiResponse<T> FailureResponse(
    string message,
    int statusCode)
    {
        return new ApiResponse<T>(
            false,
            message,
            default,
            statusCode);
    }
}