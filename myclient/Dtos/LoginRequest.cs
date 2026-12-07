
using System.Text.Json.Serialization;

namespace myclient.Dtos;
public sealed record LoginRequest
{
    [JsonPropertyName("account")]
    public required string Account { get; init; }

    [JsonPropertyName("password")]
    public required string Password { get; init; }
}

public sealed record LoginResponse
{
    [JsonPropertyName("access_token")]
    public string AccessToken { get; init; } = string.Empty;

    [JsonPropertyName("token_type")]
    public string TokenType { get; init; } = "bearer";

    [JsonPropertyName("expires_in")]
    public int ExpiresIn { get; init; }

    [JsonPropertyName("user")]
    public LoginUser? User { get; init; }
}

public sealed record LoginUser
{
    [JsonPropertyName("id")]
    public int Id { get; init; }

    [JsonPropertyName("username")]
    public string Username { get; init; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;

    [JsonPropertyName("phone")]
    public string? Phone { get; init; }

    [JsonPropertyName("email")]
    public string? Email { get; init; }

    [JsonPropertyName("organization_id")]
    public int? OrganizationId { get; init; }

    [JsonPropertyName("department_id")]
    public int? DepartmentId { get; init; }

    [JsonPropertyName("position")]
    public string? Position { get; init; }

    [JsonPropertyName("avatar_url")]
    public string? AvatarUrl { get; init; }
}

public sealed record LoginResult
{
    public bool IsSuccess { get; init; }

    public string? ErrorMessage { get; init; }

    public string? AccessToken { get; init; }

    public LoginUser? User { get; init; }

    public static LoginResult Success(
        string accessToken,
        LoginUser? user)
    {
        return new LoginResult
        {
            IsSuccess = true,
            AccessToken = accessToken,
            User = user
        };
    }

    public static LoginResult Failure(string message)
    {
        return new LoginResult
        {
            IsSuccess = false,
            ErrorMessage = message
        };
    }
}