namespace myclient.Navigation;

public interface IPageHost
{
    void DisplayPage(Control page);
}

public interface IAppRouter
{
    void AttachHost(IPageHost host);
    Task NavigateAsync(string route, CancellationToken cancellationToken = default);
}