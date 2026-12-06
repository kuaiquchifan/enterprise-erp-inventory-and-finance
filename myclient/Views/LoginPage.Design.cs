using Krypton.Toolkit;
using static myclient.Views.PageDesignFactory;
namespace myclient.Views;

public partial class LoginPage
{
    private KryptonPanel headerPanel = null!;
    private KryptonPanel rootPanel = null!;
    private KryptonPanel loginCard = null!;
    private KryptonLabel titleLabel = null!;
    private KryptonLabel subtitleLabel = null!;
    private KryptonLabel cardTitleLabel = null!;
    private KryptonLabel accountLabel = null!;
    private KryptonLabel passwordLabel = null!;
    private KryptonTextBox accountTextBox = null!;
    private KryptonTextBox passwordTextBox = null!;
    private KryptonButton loginButton = null!;
    private KryptonButton registerButton = null!;
    private KryptonButton backButton = null!;

    private void InitializeComponent()
    {
        SuspendLayout();

        BorderStyle = BorderStyle.FixedSingle;
        BackColor = Color.FromArgb(244, 247, 252);
        Padding = new Padding(24);

        headerPanel = CreateHeader(
            "ERP 进销存与财务管理",
            "连接采购、库存、销售与财务",
            out titleLabel,
            out subtitleLabel);

        rootPanel = new KryptonPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(32),
            StateCommon =
            {
                Color1 = Color.FromArgb(244, 247, 252)
            }
        };

        loginCard = new KryptonPanel
        {
            Size = new Size(560, 430),
            StateCommon =
            {
                Color1 = Color.White,
                ColorStyle = PaletteColorStyle.Solid
            }
        };

        cardTitleLabel = CreateCenteredLabel(
            "用户登录",
            new Rectangle(30, 35, 500, 42),
            18,
            Color.FromArgb(48, 104, 197));

        accountLabel = CreateFieldLabel("账号", 60, 105);
        accountTextBox = CreateTextBox(60, 135);
        accountTextBox.CueHint.CueHintText = "请输入手机号或邮箱";

        passwordLabel = CreateFieldLabel("密码", 60, 185);
        passwordTextBox = CreateTextBox(60, 215);
        passwordTextBox.PasswordChar = '●';
        passwordTextBox.CueHint.CueHintText = "请输入登录密码";

        loginButton = new KryptonButton
        {
            Text = "登录",
            Size = new Size(210, 46),
            Location = new Point(60, 290)
        };
        StylePrimaryButton(loginButton);

        registerButton = new KryptonButton
        {
            Text = "注册账号",
            Size = new Size(210, 46),
            Location = new Point(290, 290)
        };
        StyleSecondaryButton(registerButton);

        backButton = new KryptonButton
        {
            Text = "返回首页",
            Size = new Size(440, 38),
            Location = new Point(60, 355)
        };
        StyleLinkButton(backButton);

        loginCard.Controls.AddRange(
        [
            cardTitleLabel,
            accountLabel,
            accountTextBox,
            passwordLabel,
            passwordTextBox,
            loginButton,
            registerButton,
            backButton
        ]);

        rootPanel.Controls.Add(loginCard);
        Controls.Add(rootPanel);
        Controls.Add(headerPanel);

        rootPanel.Layout += (_, _) => CenterCard();

        ResumeLayout(false);
        CenterCard();
    }

    private void CenterCard()
    {
        loginCard.Left = (rootPanel.ClientSize.Width - loginCard.Width) / 2;
        loginCard.Top = (rootPanel.ClientSize.Height - loginCard.Height) / 2;
    }
}