using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using myclient.Dtos;
namespace myclient.Services;

public sealed class AuthService : IAuthService
{
    private readonly HttpClient _httpClient;
    private static readonly JsonSerializerOptions JsonOptions = new(
        JsonSerializerDefaults.Web);

    public AuthService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<LoginResult> LoginAsync(
        string account,
        string password,
        CancellationToken cancellationToken = default)
    {
        var request = new LoginRequest
        {
            Account = account,
            Password = password
        };

        using var response = await _httpClient.PostAsJsonAsync(
            "api/auth/login",
            request,
            JsonOptions,
            cancellationToken);

        if (response.IsSuccessStatusCode)
        {
            var login = await response.Content.ReadFromJsonAsync<LoginResponse>(
                JsonOptions,
                cancellationToken);

            if (login is null ||
                string.IsNullOrWhiteSpace(login.AccessToken))
            {
                return LoginResult.Failure("服务端返回了无效的登录结果。");
            }

            return LoginResult.Success(login.AccessToken, login.User);
        }

        var message = await ReadErrorMessageAsync(
            response,
            cancellationToken);

        return response.StatusCode switch
        {
            HttpStatusCode.Unauthorized =>
                LoginResult.Failure(
                    string.IsNullOrWhiteSpace(message)
                        ? "账号或密码错误。"
                        : message),

            HttpStatusCode.Forbidden =>
                LoginResult.Failure(
                    string.IsNullOrWhiteSpace(message)
                        ? "账号已被禁用或锁定。"
                        : message),

            HttpStatusCode.UnprocessableEntity =>
                LoginResult.Failure(
                    string.IsNullOrWhiteSpace(message)
                        ? "登录参数不正确。"
                        : message),

            _ => LoginResult.Failure(
                string.IsNullOrWhiteSpace(message)
                    ? $"登录请求失败：HTTP {(int)response.StatusCode}。"
                    : message)
        };
    }

    private static async Task<string?> ReadErrorMessageAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        try
        {
            var content = await response.Content.ReadAsStringAsync(
                cancellationToken);

            if (string.IsNullOrWhiteSpace(content))
            {
                return null;
            }

            using var document = JsonDocument.Parse(content);

            if (document.RootElement.TryGetProperty(
                    "detail",
                    out var detail))
            {
                return detail.ValueKind == JsonValueKind.String
                    ? detail.GetString()
                    : detail.ToString();
            }

            return null;
        }
        catch (JsonException)
        {
            return null;
        }
    }


    public async Task<RegisterResult> RegisterAsync(
        string name,
        string account,
        string password,
        CancellationToken cancellationToken = default)
    {
        var request = new RegisterRequest
        {
            Name = name,
            Account = account,
            Password = password
        };

        using var response = await _httpClient.PostAsJsonAsync(
            "api/auth/register",
            request,
            JsonOptions,
            cancellationToken);

        if (response.IsSuccessStatusCode)
        {
            var result =
                await response.Content.ReadFromJsonAsync<RegisterResponse>(
                    JsonOptions,
                    cancellationToken);

            if (result?.User is null)
            {
                return RegisterResult.Failure(
                    "服务端返回了无效的注册结果。");
            }

            return RegisterResult.Success(
                result.Message ?? "注册成功。",
                result.User);
        }

        var message = await ReadErrorMessageAsync(
            response,
            cancellationToken);

        return RegisterResult.Failure(
            message ?? $"注册失败：HTTP {(int)response.StatusCode}。");
    }

    public async Task<AuthOperationResult> LogoutAsync(
        string accessToken,
        CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            "api/auth/logout");

        request.Headers.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue(
                "Bearer",
                accessToken);

        using var response = await _httpClient.SendAsync(
            request,
            cancellationToken);

        if (response.IsSuccessStatusCode)
        {
            return AuthOperationResult.Success("退出登录成功。");
        }

        var message = await ReadErrorMessageAsync(
            response,
            cancellationToken);

        return AuthOperationResult.Failure(
            message ?? "服务端退出失败。");
    }









}
