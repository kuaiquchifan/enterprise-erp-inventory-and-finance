using myclient.Dtos;
namespace myclient.Services;

public interface IAppSession
{
    string? AccessToken { get; }

    LoginUser? CurrentUser { get; }

    bool IsAuthenticated { get; }

    void SignIn(string accessToken, LoginUser? user);

    void SignOut();
}