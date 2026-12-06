namespace myclient.Views;

public partial class HomePage : UserControl, IHomeView
{
    public HomePage()
    {
        InitializeComponent();
        WireViewEvents();
    }

    public event EventHandler? LoginRequested;
    public event EventHandler? RegisterRequested;

    private void WireViewEvents()
    {
        loginButton.Click += (_, _) =>
            LoginRequested?.Invoke(this, EventArgs.Empty);

        registerButton.Click += (_, _) =>
            RegisterRequested?.Invoke(this, EventArgs.Empty);
    }

    public void SetUserName(string? userName)
    {
        welcomeLabel.Text = string.IsNullOrWhiteSpace(userName)
            ? "欢迎使用企业 ERP 管理系统"
            : $"欢迎，{userName}";
    }
}