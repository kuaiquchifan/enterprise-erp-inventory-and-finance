using myclient.Dtos;
namespace myclient.Services;

public sealed class AppSession : IAppSession
{
    public string? AccessToken { get; private set; }

    public LoginUser? CurrentUser { get; private set; }

    public bool IsAuthenticated =>
        !string.IsNullOrWhiteSpace(AccessToken);

    public void SignIn(string accessToken, LoginUser? user)
    {
        AccessToken = accessToken;
        CurrentUser = user;
    }

    public void SignOut()
    {
        AccessToken = null;
        CurrentUser = null;
    }
}