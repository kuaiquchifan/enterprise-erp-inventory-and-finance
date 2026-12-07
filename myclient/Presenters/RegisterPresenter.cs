using myclient.Navigation;
using myclient.Services;
using myclient.Views;

namespace myclient.Presenters;

public class RegisterPresenter : IPresenter
{
    private readonly IRegisterView _view;
    private readonly IAppRouter _router;
    private readonly IAuthService _authService;
    private bool _isDisposed;

    public RegisterPresenter(IRegisterView view, IAppRouter router, IAuthService authService)
    {
        _view = view;
        _router = router;
        _authService = authService;

        _view.RegisterRequested += OnRegisterRequested;
        _view.LoginRequested += OnLoginRequested;
        _view.BackRequested += OnBackRequested;
    }

    public Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }

    private async void OnRegisterRequested(object? sender, EventArgs e)
    {
        var name = _view.UserName;
        var account = _view.Account;
        var password = _view.Password;

        if (string.IsNullOrWhiteSpace(name) ||
            string.IsNullOrWhiteSpace(account) ||
            string.IsNullOrWhiteSpace(password))
        {
            _view.ShowError("请完整填写注册信息。");
            return;
        }

        if (password.Length < 8)
        {
            _view.ShowError("密码长度至少为8位。");
            return;
        }

        if (password.Length > 72)
        {
            _view.ShowError("密码长度不能超过72位。");
            return;
        }

        if (password != _view.ConfirmPassword)
        {
            _view.ShowError("两次输入的密码不一致。");
            return;
        }

        _view.SetLoading(true);

        try
        {
            var result = await _authService.RegisterAsync(
                name,
                account,
                password);

            if (!result.IsSuccess)
            {
                _view.ShowError(
                    result.ErrorMessage ?? "注册失败，请稍后重试。");
                return;
            }

            _view.ShowSuccess(
                result.Message ?? "注册成功，请登录。");

            await _router.NavigateAsync(AppRoutes.Login);
        }
        catch (HttpRequestException)
        {
            _view.ShowError(
                "无法连接服务端，请确认 FastAPI 已启动。");
        }
        catch (TaskCanceledException)
        {
            _view.ShowError("注册请求超时，请稍后重试。");
        }
        catch (Exception ex)
        {
            _view.ShowError($"注册过程中发生错误：{ex.Message}");
        }
        finally
        {
            if (!_isDisposed)
            {
                _view.SetLoading(false);
            }
        }
    }

    private async void OnLoginRequested(object? sender, EventArgs e)
    {
        await _router.NavigateAsync(AppRoutes.Login);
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

        _view.RegisterRequested -= OnRegisterRequested;
        _view.LoginRequested -= OnLoginRequested;
        _view.BackRequested -= OnBackRequested;
    }
}