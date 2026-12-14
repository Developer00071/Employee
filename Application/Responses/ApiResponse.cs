using System.Net;

namespace Application.Responses;

public class ApiResponse<T>
{
    public int StatusCode { get; set; }
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
    public List<string> Errors { get; set; } = [];

    public ApiResponse()
    {
    }

    public ApiResponse(HttpStatusCode statusCode, string message, T? data)
    {
        StatusCode = (int)statusCode;
        IsSuccess = StatusCode is >= 200 and < 300;
        Message = message;
        Data = data;
    }

    public static ApiResponse<T> Ok(T data, string message)
        => new(HttpStatusCode.OK, message, data);

    public static ApiResponse<T> Created(T data, string message)
        => new(HttpStatusCode.Created, message, data);

    public static ApiResponse<T> Fail(HttpStatusCode statusCode, string message, List<string>? errors = null)
        => new(statusCode, message, default)
        {
            Errors = errors ?? []
        };
}
