namespace Contracts;

public class Result
{
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public string Error { get; }
    public ResultErrorType ErrorType { get; }

    protected Result(bool isSuccess, string error, ResultErrorType errorType)
    {
        IsSuccess = isSuccess;
        Error = error;
        ErrorType = errorType;
    }

    public static Result Success() =>
        new(true, string.Empty, ResultErrorType.None);

    /// <summary>Creates a failed result.</summary>
    public static Result Failure(string error, ResultErrorType errorType) =>
        new(false, error, errorType);
}


public class Result<T> : Result
{
    public T? Value { get; }

    private Result(T value, bool isSuccess, string error, ResultErrorType errorType)
        : base(isSuccess, error, errorType)
    {
        Value = value;
    }

    public static Result<T> Success(T value) =>
        new(value, true, string.Empty, ResultErrorType.None);

    public static new Result<T> Failure(string error, ResultErrorType errorType) =>
        new(default!, false, error, errorType);
}


public enum ResultErrorType
{
    None,
    NotFound,
    Validation,
    Persistence,
    Unexpected
}
