using System.Text.Json.Serialization;
using myclient.Services;

namespace myclient.Dtos;

public class RegisterRequest
{
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    [JsonPropertyName("account")]
    public required string Account { get; init; }

    [JsonPropertyName("password")]
    public required string Password { get; init; }
}

public class RegisterResponse
{
    [JsonPropertyName("message")]
    public string? Message { get; init; }

    [JsonPropertyName("user")]
    public LoginUser? User { get; init; }
}

public class RegisterResult
{
    public bool IsSuccess { get; init; }
    public string? Message { get; init; }
    public string? ErrorMessage { get; init; }
    public LoginUser? User { get; init; }

    public static RegisterResult Success(
        string message,
        LoginUser user)
    {
        return new RegisterResult
        {
            IsSuccess = true,
            Message = message,
            User = user
        };
    }

    public static RegisterResult Failure(string message)
    {
        return new RegisterResult
        {
            ErrorMessage = message
        };
    }
}