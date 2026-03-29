namespace MealPilot.Application.DTOs;

public class OperationResult<T>
{
    public bool Success { get; }
    public T? Data { get; }
    public string Message { get; }
    public IReadOnlyList<string> Errors { get; }

    private OperationResult(bool success, T? data, string message, IReadOnlyList<string>? errors = null)
    {
        Success = success;
        Data = data;
        Message = message;
        Errors = errors ?? Array.Empty<string>();
    }

    public static OperationResult<T> Ok(T data, string message = "") =>
        new(true, data, message);

    public static OperationResult<T> Fail(string message, IReadOnlyList<string>? errors = null) =>
        new(false, default, message, errors);
}
