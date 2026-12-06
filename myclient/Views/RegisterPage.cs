namespace myclient.Views;

public partial class RegisterPage : UserControl, IRegisterView
{
    public RegisterPage()
    {
        InitializeComponent();
        WireEvents();
    }

    public string UserName => userNameTextBox.Text.Trim();
    public string Account => accountTextBox.Text.Trim();
    public string Password => passwordTextBox.Text;
    public string ConfirmPassword => confirmPasswordTextBox.Text;

    public event EventHandler? RegisterRequested;
    public event EventHandler? LoginRequested;
    public event EventHandler? BackRequested;

    private void WireEvents()
    {
        registerButton.Click += (_, _) =>
            RegisterRequested?.Invoke(this, EventArgs.Empty);

        loginButton.Click += (_, _) =>
            LoginRequested?.Invoke(this, EventArgs.Empty);

        backButton.Click += (_, _) =>
            BackRequested?.Invoke(this, EventArgs.Empty);
    }

    public void SetLoading(bool loading)
    {
        registerButton.Enabled = !loading;
        registerButton.Text = loading ? "注册中……" : "注册";
    }

    public void ShowError(string message)
    {
        MessageBox.Show(
            this,
            message,
            "注册失败",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);
    }

    public void ShowSuccess(string message)
    {
        MessageBox.Show(
            this,
            message,
            "注册成功",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }
}