using Krypton.Toolkit;
using static myclient.Views.PageDesignFactory;

namespace myclient.Views;

public partial class HomePage
{
    private KryptonPanel headerPanel = null!;
    private KryptonPanel rootPanel = null!;
    private KryptonPanel welcomeCard = null!;
    private KryptonLabel titleLabel = null!;
    private KryptonLabel subtitleLabel = null!;
    private KryptonLabel welcomeLabel = null!;
    private KryptonLabel descriptionLabel = null!;
    private KryptonButton loginButton = null!;
    private KryptonButton registerButton = null!;

    private void InitializeComponent()
    {
        SuspendLayout();
        BorderStyle = BorderStyle.FixedSingle;
        BackColor = Color.FromArgb(244, 247, 252);
        Padding = new Padding(24);


        rootPanel = new KryptonPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(32),
            StateCommon =
            {
                Color1 = Color.FromArgb(244, 247, 252)
            }
        };

        welcomeCard = new KryptonPanel
        {
            Size = new Size(600, 350),
            StateCommon =
            {
                Color1 = Color.White,
                ColorStyle = PaletteColorStyle.Solid
            }
        };

        headerPanel = CreateHeader(
            "ERP 进销存与财务管理",
            "连接采购、库存、销售与财务",
            out titleLabel,
            out subtitleLabel);


        welcomeLabel = new KryptonLabel
        {
            AutoSize = false,
            Text = "欢迎使用企业 ERP 管理系统",
            Bounds = new Rectangle(30, 70, 540, 42),
            StateCommon =
            {
                ShortText =
                {
                    Color1 = Color.FromArgb(48, 104, 197),
                    Font = new Font("Microsoft YaHei UI", 16, FontStyle.Bold),
                    TextH = PaletteRelativeAlign.Center,
                    TextV = PaletteRelativeAlign.Center
                }
            }
        };

        descriptionLabel = new KryptonLabel
        {
            AutoSize = false,
            Text = "统一管理企业经营数据，让业务与财务协同更高效。",
            Bounds = new Rectangle(40, 125, 520, 52),
            StateCommon =
            {
                ShortText =
                {
                    Color1 = Color.FromArgb(100, 110, 125),
                    Font = new Font("Microsoft YaHei UI", 10.5f),
                    TextH = PaletteRelativeAlign.Center,
                    TextV = PaletteRelativeAlign.Center
                }
            }
        };

        loginButton = new KryptonButton
        {
            Text = "登录",
            Size = new Size(205, 46),
            Location = new Point(85, 220)
        };
        StylePrimaryButton(loginButton);

        registerButton = new KryptonButton
        {
            Text = "注册",
            Size = new Size(205, 46),
            Location = new Point(310, 220)
        };
        StyleSecondaryButton(registerButton);

        welcomeCard.Controls.AddRange(
        [
            welcomeLabel,
            descriptionLabel,
            loginButton,
            registerButton
        ]);

        rootPanel.Controls.Add(welcomeCard);
        Controls.Add(rootPanel);
        Controls.Add(headerPanel);

        rootPanel.Layout += (_, _) => CenterWelcomeCard();

        ResumeLayout(false);
        CenterWelcomeCard();
    }

    private void CenterWelcomeCard()
    {
        welcomeCard.Left = (rootPanel.ClientSize.Width - welcomeCard.Width) / 2;
        welcomeCard.Top = (rootPanel.ClientSize.Height - welcomeCard.Height) / 2;
    }

    private static void StylePrimaryButton(KryptonButton button)
    {
        button.StateCommon.Border.Rounding = 10;

        // 鼠标未悬浮时：浅蓝色
        button.StateCommon.Back.Color1 = Color.FromArgb(91, 158, 235);
        button.StateCommon.Back.Color2 = Color.FromArgb(91, 158, 235);
        button.StateCommon.Content.ShortText.Color1 = Color.Black;
        button.StateCommon.Content.ShortText.Font =
            new Font("Microsoft YaHei UI", 11, FontStyle.Bold);

        // 鼠标悬浮
        button.StateTracking.Back.Color1 = Color.FromArgb(64, 137, 221);
        button.StateTracking.Back.Color2 = Color.FromArgb(64, 137, 221);

        // 按下
        button.StatePressed.Back.Color1 = Color.FromArgb(45, 113, 194);
        button.StatePressed.Back.Color2 = Color.FromArgb(45, 113, 194);
    }

    private static void StyleSecondaryButton(KryptonButton button)
    {
        button.StateCommon.Border.Draw = InheritBool.True;
        button.StateCommon.Border.Rounding = 10;
        button.StateCommon.Border.Color1 = Color.FromArgb(44, 111, 214);
        button.StateCommon.Border.Width = 1;
        button.StateCommon.Back.Color1 = Color.White;
        button.StateCommon.Back.Color2 = Color.White;
        button.StateCommon.Content.ShortText.Color1 =
            Color.FromArgb(44, 111, 214);
        button.StateCommon.Content.ShortText.Font =
            new Font("Microsoft YaHei UI", 11, FontStyle.Bold);

        button.StateTracking.Back.Color1 = Color.FromArgb(238, 245, 255);
        button.StateTracking.Back.Color2 = Color.FromArgb(238, 245, 255);
    }
}