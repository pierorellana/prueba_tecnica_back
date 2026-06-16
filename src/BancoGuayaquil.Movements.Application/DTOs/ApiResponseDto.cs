namespace BancoGuayaquil.Movements.Application.DTOs;

public sealed class ApiResponseDto<T>
{
    public string? Message { get; init; }

    public T? Data { get; init; }

    public object? Error { get; init; }

    public static ApiResponseDto<T> Success(T data, string? message = null)
    {
        return new ApiResponseDto<T>
        {
            Message = message,
            Data = data,
            Error = null
        };
    }

    public static ApiResponseDto<T> Failure(object error, string? message = null)
    {
        return new ApiResponseDto<T>
        {
            Message = message,
            Data = default,
            Error = error
        };
    }
}
