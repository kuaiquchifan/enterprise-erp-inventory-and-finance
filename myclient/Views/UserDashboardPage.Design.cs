using Krypton.Toolkit;
using System.Drawing.Drawing2D;
namespace myclient.Views;

public partial class UserDashboardPage
{
    private KryptonPanel sidebar = null!;
    private KryptonPanel profilePanel = null!;
    private KryptonPanel avatarPanel = null!;
    private KryptonLabel avatarLabel = null!;
    private KryptonLabel userNameLabel = null!;
    private FlowLayoutPanel menuPanel = null!;
    private KryptonPanel contentPanel = null!;
    private KryptonPanel headerPanel = null!;
    private KryptonPanel detailHost = null!;
    private KryptonLabel moduleTitle = null!;
    private KryptonButton logoutButton = null!;

    private void InitializeComponent()
    {
        SuspendLayout();

        Dock = DockStyle.Fill;
        BackColor = Color.FromArgb(244, 247, 252);

        sidebar = new KryptonPanel
        {
            Dock = DockStyle.Left,
            Width = 260,
            Padding = new Padding(16, 20, 16, 16),
            StateCommon =
            {
                Color1 = Color.FromArgb(28, 45, 75),
                Color2 = Color.FromArgb(28, 45, 75),
                ColorStyle = PaletteColorStyle.Solid
            }
        };

        profilePanel = new KryptonPanel
        {
            Dock = DockStyle.Top,
            Height = 112,
            StateCommon =
            {
                Color1 = Color.FromArgb(34, 55, 91),
                Color2 = Color.FromArgb(34, 55, 91),
                ColorStyle = PaletteColorStyle.Solid
            }
        };

        avatarPanel = new KryptonPanel
        {
            Size = new Size(64, 64),
            Location = new Point(8, 18),
            StateCommon =
            {
                Color1 = Color.FromArgb(91, 158, 235),
                Color2 = Color.FromArgb(91, 158, 235),
                ColorStyle = PaletteColorStyle.Solid
            }
        };

        const int radius = 18;
        using var path = new GraphicsPath();
        path.AddArc(0, 0, radius, radius, 180, 90);
        path.AddArc(
            avatarPanel.Width - radius,
            0,
            radius,
            radius,
            270,
            90);
        path.AddArc(
            avatarPanel.Width - radius,
            avatarPanel.Height - radius,
            radius,
            radius,
            0,
            90);
        path.AddArc(
            0,
            avatarPanel.Height - radius,
            radius,
            radius,
            90,
            90);
        path.CloseFigure();

        avatarPanel.Region = new Region(path);

        avatarLabel = new KryptonLabel
        {
            Dock = DockStyle.Fill,
            AutoSize = false,
            Text = "U",
            StateCommon =
            {
                ShortText =
                {
                    Color1 = Color.White,
                    Font = new Font("Microsoft YaHei UI", 22, FontStyle.Bold),
                    TextH = PaletteRelativeAlign.Center,
                    TextV = PaletteRelativeAlign.Center
                }
            }
        };

        userNameLabel = new KryptonLabel
        {
            AutoSize = false,
            Text = "用户",
            Bounds = new Rectangle(84, 30, 120, 32),
            StateCommon =
            {
                ShortText =
                {
                    Color1 = Color.White,
                    Font = new Font("Microsoft YaHei UI", 12, FontStyle.Bold),
                    TextH = PaletteRelativeAlign.Near,
                    TextV = PaletteRelativeAlign.Center
                }
            }
        };

        avatarPanel.Controls.Add(avatarLabel);
        profilePanel.Controls.Add(avatarPanel);
        profilePanel.Controls.Add(userNameLabel);

        menuPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            BackColor = Color.FromArgb(28, 45, 75),
            Padding = new Padding(0, 16, 0, 0)
        };

        foreach (var menuName in MenuItems)
        {
            var button = CreateMenuButton(menuName);
            button.Click += (_, _) => ShowModule(menuName, button);
            menuPanel.Controls.Add(button);
        }

        logoutButton = new KryptonButton
        {
            Dock = DockStyle.Bottom,
            Height = 48,
            Text = "退出登录"
        };
        StyleLogoutButton(logoutButton);
        logoutButton.Click += LogoutButton_Click;

        sidebar.Controls.Add(menuPanel);
        sidebar.Controls.Add(logoutButton);
        sidebar.Controls.Add(profilePanel);

        headerPanel = new KryptonPanel
        {
            Dock = DockStyle.Top,
            Height = 92,
            Padding = new Padding(32, 18, 32, 12),
            StateCommon =
            {
                Color1 = Color.White,
                ColorStyle = PaletteColorStyle.Solid
            }
        };

        moduleTitle = new KryptonLabel
        {
            Dock = DockStyle.Fill,
            AutoSize = false,
            StateCommon =
            {
                ShortText =
                {
                    Color1 = Color.FromArgb(28, 45, 75),
                    Font = new Font("Microsoft YaHei UI", 20, FontStyle.Bold),
                    TextH = PaletteRelativeAlign.Near,
                    TextV = PaletteRelativeAlign.Center
                }
            }
        };
        headerPanel.Controls.Add(moduleTitle);

        detailHost = new KryptonPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(32),
            StateCommon =
            {
                Color1 = Color.FromArgb(244, 247, 252),
                ColorStyle = PaletteColorStyle.Solid
            }
        };

        contentPanel = new KryptonPanel
        {
            Dock = DockStyle.Fill
        };
        contentPanel.Controls.Add(detailHost);
        contentPanel.Controls.Add(headerPanel);

        Controls.Add(contentPanel);
        Controls.Add(sidebar);

        ResumeLayout(false);
    }

    private static KryptonButton CreateMenuButton(string text)
    {
        var button = new KryptonButton
        {
            Text = text,
            Width = 228,
            Height = 52,
            Margin = new Padding(0, 0, 0, 8)
        };

        SetMenuButtonSelected(button, false);
        return button;
    }

    private static void SetMenuButtonSelected(
        KryptonButton button,
        bool selected)
    {
        var primary = Color.FromArgb(91, 158, 235);
        var primaryHover = Color.FromArgb(64, 137, 221);
        var secondary = Color.FromArgb(31, 78, 160);
        var secondaryHover = Color.FromArgb(25, 65, 135);

        var normalBackground = selected ? secondary : primary;
        var hoverBackground = selected ? secondaryHover : primaryHover;
        var textColor = selected ? Color.Black : Color.White;
        button.StateCommon.Back.Color1 = normalBackground;
        button.StateCommon.Back.Color2 = normalBackground;

        button.StateCommon.Border.Draw = InheritBool.True;
        button.StateCommon.Border.Color1 = normalBackground;
        button.StateCommon.Border.Color2 = normalBackground;
        button.StateCommon.Border.Width = 1;
        button.StateCommon.Border.Rounding = 10;

        button.StateCommon.Content.ShortText.Color1 = textColor;
        button.StateCommon.Content.ShortText.Font =
            new Font("Microsoft YaHei UI", 11, FontStyle.Bold);
        button.StateCommon.Content.ShortText.TextH =
            PaletteRelativeAlign.Center;

        button.StateTracking.Back.Color1 = hoverBackground;
        button.StateTracking.Back.Color2 = hoverBackground;
        button.StateTracking.Border.Draw = InheritBool.True;
        button.StateTracking.Border.Color1 = hoverBackground;
        button.StateTracking.Border.Color2 = hoverBackground;
        button.StateTracking.Border.Width = 1;
        button.StateTracking.Border.Rounding = 10;
        button.StateTracking.Content.ShortText.Color1 = textColor;
    }

    private static void StyleLogoutButton(KryptonButton button)
    {
        button.StateCommon.Border.Rounding = 10;
        button.StateCommon.Border.Draw = InheritBool.True;
        button.StateCommon.Border.Color1 = Color.FromArgb(184, 68, 68);
        button.StateCommon.Border.Color2 = Color.FromArgb(184, 68, 68);
        button.StateCommon.Border.Width = 1;

        button.StateCommon.Back.Color1 = Color.FromArgb(184, 68, 68);
        button.StateCommon.Back.Color2 = Color.FromArgb(184, 68, 68);
        button.StateCommon.Content.ShortText.Color1 = Color.White;
        button.StateCommon.Content.ShortText.Font =
            new Font("Microsoft YaHei UI", 11, FontStyle.Bold);

        button.StateTracking.Back.Color1 = Color.FromArgb(160, 54, 54);
        button.StateTracking.Back.Color2 = Color.FromArgb(160, 54, 54);
        button.StateTracking.Border.Draw = InheritBool.True;
        button.StateTracking.Border.Rounding = 10;
        button.StateTracking.Border.Color1 = Color.FromArgb(160, 54, 54);
        button.StateTracking.Border.Color2 = Color.FromArgb(160, 54, 54);
        button.StateTracking.Border.Width = 1;
    }
}