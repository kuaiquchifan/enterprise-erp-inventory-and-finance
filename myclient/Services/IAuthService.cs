using myclient.Dtos;
namespace myclient.Services;

public interface IAuthService
{
    Task<LoginResult> LoginAsync(
        string account,
        string password,
        CancellationToken cancellationToken = default);

    Task<RegisterResult> RegisterAsync(
        string name,
        string account,
        string password,
        CancellationToken cancellationToken = default);

    Task<AuthOperationResult> LogoutAsync(
        string accessToken,
        CancellationToken cancellationToken = default);
}