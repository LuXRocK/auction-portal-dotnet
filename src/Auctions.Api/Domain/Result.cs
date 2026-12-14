using System.Diagnostics.CodeAnalysis;

namespace Auctions.Api.Domain;

public enum ErrorType
{
    NotFound,
    Validation,
    Forbidden,
    Conflict
}

public class Result<T>
{
    public T? Value { get; }
    public ErrorType? Error { get; } 
    public string? Message { get; }
    [MemberNotNullWhen(false, nameof(Error), nameof(Message))]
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
    public static Result<T> Forbidden(string message) => new(default, ErrorType.Forbidden, message);
    public static Result<T> Conflict(string message) => new(default, ErrorType.Conflict, message);
    public static Result<T> Failure(ErrorType error, string message) => new(default, error, message);
}