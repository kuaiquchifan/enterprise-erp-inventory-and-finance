using myclient.ViewModels;

namespace myclient.Services;

public interface IHomeService
{
    Task<HomeViewModel> LoadDashboardAsync(
        CancellationToken cancellationToken = default);
}