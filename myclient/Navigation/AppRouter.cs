using Microsoft.Extensions.DependencyInjection;
using myclient.Presenters;
using myclient.Views;
namespace myclient.Navigation;

public class AppRouter : IAppRouter
{
    private readonly IServiceProvider _services;
    private IPageHost? _host;
    private IDisposable? _activePresenter;
    private Control? _activePage;

    public AppRouter(IServiceProvider services)
    {
        _services = services;
    }

    public void AttachHost(IPageHost host)
    {
        _host = host;
    }

    public async Task NavigateAsync(
        string route,
        CancellationToken cancellationToken = default)
    {
        if (_host is null)
            throw new InvalidOperationException("路由器尚未绑定页面容器。");

        var (page, presenter) = route switch
        {
            AppRoutes.Home => CreatePage<HomePage, HomePresenter>(),
            AppRoutes.Login => CreatePage<LoginPage, LoginPresenter>(),
            AppRoutes.Register => CreatePage<RegisterPage, RegisterPresenter>(),
            AppRoutes.Dashboard =>
                ((Control)_services.GetRequiredService<UserDashboardPage>(),
                (IPresenter?)null),
            _ => throw new ArgumentException($"未知路由：{route}", nameof(route))
        };

        if (presenter is not null)
        {
            await presenter.InitializeAsync(cancellationToken);
        }

        var oldPage = _activePage;
        var oldPresenter = _activePresenter;

        _activePresenter = presenter as IDisposable;
        _activePage = page;

        _host.DisplayPage(page);

        oldPresenter?.Dispose();
        oldPage?.Dispose();
    }

    private (Control Page, IPresenter Presenter)
        CreatePage<TPage, TPresenter>()
        where TPage : Control
        where TPresenter : IPresenter
    {
        var page = _services.GetRequiredService<TPage>();

        var presenter = ActivatorUtilities.CreateInstance<TPresenter>(
            _services,
            page);

        return (page, presenter);
    }
}