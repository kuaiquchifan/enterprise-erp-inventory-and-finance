public sealed record AuthOperationResult
{
    public bool IsSuccess { get; init; }

    public string? Message { get; init; }

    public string? ErrorMessage { get; init; }

    public static AuthOperationResult Success(string message)
    {
        return new AuthOperationResult
        {
            IsSuccess = true,
            Message = message
        };
    }

    public static AuthOperationResult Failure(string message)
    {
        return new AuthOperationResult
        {
            ErrorMessage = message
        };
    }
}