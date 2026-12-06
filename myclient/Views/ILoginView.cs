namespace myclient.Views;

public interface ILoginView
{
    string Account { get; }
    string Password { get; }

    event EventHandler? LoginRequested;
    event EventHandler? RegisterRequested;
    event EventHandler? BackRequested;

    void SetLoading(bool loading);
    void ShowError(string message);
}