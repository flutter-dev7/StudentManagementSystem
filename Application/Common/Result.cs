using System;
using Domain.Enums;

namespace Application.Common;

public class Result<T>
{
    public bool IsSuccess { get; set; }
    public T? Data { get; set; }
    public string? Error { get; set; }
    public ErrorType? ErrorType { get; set; }

    public Result(T data)
    {
        IsSuccess = true;
        Data = data;
    }

    public Result(string? error, ErrorType errorType)
    {
        IsSuccess = false;
        Error = error;
        ErrorType = errorType;
    }

    public static Result<T> Ok(T data) => new(data);
    public static Result<T> Fail(string error, ErrorType errorType = Domain.Enums.ErrorType.Unknown) => new(error, errorType);
}
