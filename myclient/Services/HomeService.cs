using myclient.ViewModels;

namespace myclient.Services;

public class HomeService : IHomeService
{
    public async Task<HomeViewModel> LoadDashboardAsync(
        CancellationToken cancellationToken = default)
    {
        await Task.Delay(150, cancellationToken);

        return new HomeViewModel
        {
            InventoryAmount = 1_286_500.00m,
            ReceivableAmount = 452_300.00m,
            UpdatedAt = DateTime.Now
        };
    }
}