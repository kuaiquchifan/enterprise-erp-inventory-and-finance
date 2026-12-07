using myclient.Navigation;
using myclient.Views;

namespace myclient.Presenters;

public interface IPresenter : IDisposable
{
    Task InitializeAsync(CancellationToken cancellationToken = default);
}


public class HomePresenter : IPresenter
{
    private readonly IHomeView _view;
    private readonly IAppRouter _router;
    public HomePresenter(IHomeView view, IAppRouter router)
    {
        _view = view;
        _router = router;

        _view.LoginRequested += OnLoginRequested;
        _view.RegisterRequested += OnRegisterRequested;
    }

    public Task InitializeAsync(
        CancellationToken cancellationToken = default)
    {
        _view.SetUserName(null);
        return Task.CompletedTask;
    }
    
    private async void OnLoginRequested(object? sender, EventArgs e)
    {
        await _router.NavigateAsync(AppRoutes.Login);
    }

    private async void OnRegisterRequested(object? sender, EventArgs e)
    {
        await _router.NavigateAsync(AppRoutes.Register);
    }

    public void Dispose()
    {
        _view.LoginRequested -= OnLoginRequested;
        _view.RegisterRequested -= OnRegisterRequested;
    }
}