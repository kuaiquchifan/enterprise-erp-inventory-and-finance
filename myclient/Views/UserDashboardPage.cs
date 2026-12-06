using myclient.Navigation;
using Krypton.Toolkit;
using myclient.Views.Modules;
using myclient.Services;
namespace myclient.Views;

public partial class UserDashboardPage : UserControl
{
    private readonly Dictionary<string, Func<Control>> _detailFactories = new();
    private KryptonButton? _selectedMenuButton;
    private readonly IAppRouter _router;
    private readonly IAuthService _authService;
    private readonly IAppSession _session;
    private readonly Dictionary<string, Control> _modulePages = new();

    private static readonly string[] MenuItems =
    [
        "基础资料",
        "采购管理",
        "销售管理",
        "库存管理",
        "财务管理",
        "报表管理",
        "系统管理"
    ];

    public UserDashboardPage(IAppRouter router, IAuthService authService, IAppSession session)
    {
        _router = router;
        _authService = authService;
        _session = session;

        InitializeComponent();

        if (_session.CurrentUser is not null)
        {
            userNameLabel.Text = _session.CurrentUser.Name;
            avatarLabel.Text = _session.CurrentUser.Name[..1];
        }
        RegisterDetailPage(
            MenuItems[0],
            static () => new BasicDataPage());
        RegisterDetailPage(
            MenuItems[1],
            static () => new PurchaseManagementPage());
        RegisterDetailPage(
            MenuItems[2],
            static () => new SalesManagementPage());
        RegisterDetailPage(
            MenuItems[3],
            static () => new InventoryManagementPage());
        RegisterDetailPage(
            MenuItems[4],
            static () => new FinanceManagementPage());
        RegisterDetailPage(
            MenuItems[5],
            static () => new ReportsManagementPage());
        RegisterDetailPage(
            MenuItems[6],
            static () => new SystemManagementPage());
        ShowModule(MenuItems[0]);
    }

    /// <summary>
    /// 为菜单注册已经实现的详情页面。
    /// </summary>
    public void RegisterDetailPage(
        string menuName,
        Func<Control> pageFactory)
    {
        _detailFactories[menuName] = pageFactory;
    }

    private async void LogoutButton_Click(object? sender, EventArgs e)
    {
        logoutButton.Enabled = false;

        try
        {
            if (_session.IsAuthenticated &&
                _session.AccessToken is not null)
            {
                try
                {
                    await _authService.LogoutAsync(
                        _session.AccessToken);
                }
                catch (HttpRequestException)
                {
                    // 即使服务端不可达，本地仍必须完成退出。
                }
                catch (TaskCanceledException)
                {
                    // 请求超时仍清除本地登录状态。
                }
            }

            _session.SignOut();
            await _router.NavigateAsync(AppRoutes.Login);
        }
        finally
        {
            if (!IsDisposed)
            {
                logoutButton.Enabled = true;
            }
        }
    }
    private void ShowModule(
        string menuName,
        KryptonButton? button = null)
    {
        button ??= menuPanel.Controls
            .OfType<KryptonButton>()
            .FirstOrDefault(item => item.Text == menuName);

        if (_selectedMenuButton is not null)
            SetMenuButtonSelected(_selectedMenuButton, false);

        if (button is not null)
        {
            SetMenuButtonSelected(button, true);
            _selectedMenuButton = button;
        }

        moduleTitle.Text = menuName;

        // 页面只创建一次，后续切换直接复用
        if (!_modulePages.TryGetValue(menuName, out var detailPage))
        {
            detailPage = _detailFactories.TryGetValue(
                menuName,
                out var factory)
                ? factory()
                : CreateComingSoonPage(menuName);

            detailPage.Dock = DockStyle.Fill;
            detailPage.Visible = false;

            detailHost.SuspendLayout();
            try
            {
                detailHost.Controls.Add(detailPage);
                _modulePages.Add(menuName, detailPage);
            }
            finally
            {
                detailHost.ResumeLayout(false);
            }
        }

        // 切换显示状态时避免重复布局
        detailHost.SuspendLayout();
        try
        {
            foreach (Control page in detailHost.Controls)
                page.Visible = ReferenceEquals(page, detailPage);

            detailPage.BringToFront();
        }
        finally
        {
            detailHost.ResumeLayout(performLayout: true);
        }
    }
    private static Control CreateComingSoonPage(string menuName)
    {
        var panel = new Panel
        {
            BackColor = Color.White
        };

        var icon = new Label
        {
            Text = "ERP",
            AutoSize = false,
            Dock = DockStyle.Top,
            Height = 140,
            ForeColor = Color.FromArgb(91, 158, 235),
            Font = new Font("Microsoft YaHei UI", 34, FontStyle.Bold),
            TextAlign = ContentAlignment.BottomCenter
        };

        var title = new Label
        {
            Text = $"{menuName}功能正在建设中",
            Dock = DockStyle.Top,
            Height = 58,
            ForeColor = Color.FromArgb(28, 45, 75),
            Font = new Font("Microsoft YaHei UI", 18, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter
        };

        var message = new Label
        {
            Text = "敬请期待",
            Dock = DockStyle.Top,
            Height = 42,
            ForeColor = Color.FromArgb(112, 124, 143),
            Font = new Font("Microsoft YaHei UI", 12),
            TextAlign = ContentAlignment.MiddleCenter
        };

        panel.Controls.Add(message);
        panel.Controls.Add(title);
        panel.Controls.Add(icon);

        return panel;
    }
}