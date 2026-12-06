namespace Auctions.Api.Domain;

public enum ErrorType
{
    NotFound,
    Validation
}

public class Result<T>
{
    public T? Value { get; }
    
    public ErrorType? Error { get; }

    public string? Message { get; }

    public bool IsSuccess => Error is null;

    private Result(T? value, ErrorType? error, string? message)
    {
        Value = value;
        Error = error;
        Message = message;
    }

    public static Result<T> Success(T value) => new(value, null, null);

    public static Result<T> NotFound(string message) => new(default, ErrorType.NotFound, message);

    public static Result<T> Invalid(string message) => new(default, ErrorType.Validation, message);
}