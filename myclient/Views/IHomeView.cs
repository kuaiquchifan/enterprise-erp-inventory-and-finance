using myclient.ViewModels;

namespace myclient.Views;

public interface IHomeView
{
    event EventHandler? LoginRequested;
    event EventHandler? RegisterRequested;

    void SetUserName(string? userName);

}