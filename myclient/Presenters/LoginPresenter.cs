using myclient.Navigation;
using myclient.Services;
using myclient.Views;

namespace myclient.Presenters;

public class LoginPresenter : IPresenter
{
    private readonly ILoginView _view;
    private readonly IAppRouter _router;
    private readonly IAuthService _authService;
    private readonly IAppSession _session;
    private bool _isDisposed;

    public LoginPresenter(ILoginView view, IAppRouter router, IAuthService authService, IAppSession session)
    {
        _view = view;
        _router = router;
        _authService = authService;
        _session = session;

        _view.LoginRequested += OnLoginRequested;
        _view.RegisterRequested += OnRegisterRequested;
        _view.BackRequested += OnBackRequested;
    }

    public Task InitializeAsync(
        CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }

    private async void OnLoginRequested(object? sender, EventArgs e)
    {
        var account = _view.Account;
        var password = _view.Password;

        if (string.IsNullOrWhiteSpace(account) ||
            string.IsNullOrWhiteSpace(password))
        {
            _view.ShowError("请输入账号和密码。");
            return;
        }

        _view.SetLoading(true);

        try
        {
            var result = await _authService.LoginAsync(
                account,
                password);

            if (!result.IsSuccess ||
                string.IsNullOrWhiteSpace(result.AccessToken))
            {
                _view.ShowError(
                    result.ErrorMessage ?? "登录失败，请稍后重试。");
                return;
            }

            _session.SignIn(
                result.AccessToken,
                result.User);

            await _router.NavigateAsync(AppRoutes.Dashboard);
        }
        catch (HttpRequestException)
        {
            _view.ShowError(
                "无法连接登录服务，请确认 FastAPI 后端已经启动。");
        }
        catch (TaskCanceledException)
        {
            _view.ShowError("登录请求超时，请稍后重试。");
        }
        catch (Exception ex)
        {
            _view.ShowError($"登录过程中发生错误：{ex.Message}");
        }
        finally
        {
            if (!_isDisposed)
            {
                _view.SetLoading(false);
            }
        }
    }


    private async void OnRegisterRequested(object? sender, EventArgs e)
    {
        await _router.NavigateAsync(AppRoutes.Register);
    }

    private async void OnBackRequested(object? sender, EventArgs e)
    {
        await _router.NavigateAsync(AppRoutes.Home);
    }

    public void Dispose()
    {
        if (_isDisposed)
        {
            return;
        }

        _isDisposed = true;

        _view.LoginRequested -= OnLoginRequested;
        _view.RegisterRequested -= OnRegisterRequested;
        _view.BackRequested -= OnBackRequested;
    }
}