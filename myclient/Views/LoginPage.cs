namespace myclient.Views;

public  partial class LoginPage : UserControl, ILoginView
{
    public LoginPage()
    {
        InitializeComponent();
        WireEvents();
    }

    public string Account => accountTextBox.Text.Trim();
    public string Password => passwordTextBox.Text;

    public event EventHandler? LoginRequested;
    public event EventHandler? RegisterRequested;
    public event EventHandler? BackRequested;

    private void WireEvents()
    {
        loginButton.Click += (_, _) =>
            LoginRequested?.Invoke(this, EventArgs.Empty);

        registerButton.Click += (_, _) =>
            RegisterRequested?.Invoke(this, EventArgs.Empty);

        backButton.Click += (_, _) =>
            BackRequested?.Invoke(this, EventArgs.Empty);
    }

    public void SetLoading(bool loading)
    {
        loginButton.Enabled = !loading;
        registerButton.Enabled = !loading;
        backButton.Enabled = !loading;
        loginButton.Text = loading ? "登录中……" : "登录";
    }

    public void ShowError(string message)
    {
        MessageBox.Show(
            this,
            message,
            "登录失败",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);
    }
}