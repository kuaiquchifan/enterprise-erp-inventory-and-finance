namespace myclient.Views;

public interface IRegisterView
{
    string UserName { get; }
    string Account { get; }
    string Password { get; }
    string ConfirmPassword { get; }

    event EventHandler? RegisterRequested;
    event EventHandler? LoginRequested;
    event EventHandler? BackRequested;

    void SetLoading(bool loading);
    void ShowError(string message);
    void ShowSuccess(string message);
}