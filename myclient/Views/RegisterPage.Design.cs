using Krypton.Toolkit;
using static myclient.Views.PageDesignFactory;
namespace myclient.Views;

public partial class RegisterPage
{
    private KryptonPanel headerPanel = null!;
    private KryptonPanel rootPanel = null!;
    private KryptonPanel registerCard = null!;
    private KryptonLabel titleLabel = null!;
    private KryptonLabel subtitleLabel = null!;
    private KryptonLabel cardTitleLabel = null!;
    private KryptonTextBox userNameTextBox = null!;
    private KryptonTextBox accountTextBox = null!;
    private KryptonTextBox passwordTextBox = null!;
    private KryptonTextBox confirmPasswordTextBox = null!;
    private KryptonButton registerButton = null!;
    private KryptonButton loginButton = null!;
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

        registerCard = new KryptonPanel
        {
            Size = new Size(560, 590),
            StateCommon =
            {
                Color1 = Color.White,
                ColorStyle = PaletteColorStyle.Solid
            }
        };

        cardTitleLabel = CreateCenteredLabel(
            "注册企业账号",
            new Rectangle(30, 25, 500, 42),
            18,
            Color.FromArgb(48, 104, 197));

        var fields = new List<Control>();

        fields.Add(CreateFieldLabel("用户姓名", 60, 85));
        userNameTextBox = CreateTextBox(60, 113);
        userNameTextBox.CueHint.CueHintText = "请输入用户姓名";

        fields.Add(CreateFieldLabel("手机号或邮箱", 60, 165));
        accountTextBox = CreateTextBox(60, 193);
        accountTextBox.CueHint.CueHintText = "用于登录的手机号或邮箱";

        fields.Add(CreateFieldLabel("登录密码", 60, 245));
        passwordTextBox = CreateTextBox(60, 273);
        passwordTextBox.PasswordChar = '●';
        passwordTextBox.CueHint.CueHintText = "请输入登录密码";

        fields.Add(CreateFieldLabel("确认密码", 60, 325));
        confirmPasswordTextBox = CreateTextBox(60, 353);
        confirmPasswordTextBox.PasswordChar = '●';
        confirmPasswordTextBox.CueHint.CueHintText = "请再次输入密码";

        registerButton = new KryptonButton
        {
            Text = "注册",
            Size = new Size(210, 46),
            Location = new Point(60, 435)
        };
        StylePrimaryButton(registerButton);

        loginButton = new KryptonButton
        {
            Text = "已有账号登录",
            Size = new Size(210, 46),
            Location = new Point(290, 435)
        };
        StyleSecondaryButton(loginButton);

        backButton = new KryptonButton
        {
            Text = "返回首页",
            Size = new Size(440, 38),
            Location = new Point(60, 500)
        };
        StyleLinkButton(backButton);

        registerCard.Controls.AddRange(
        [
            cardTitleLabel,
            .. fields,
            userNameTextBox,
            accountTextBox,
            passwordTextBox,
            confirmPasswordTextBox,
            registerButton,
            loginButton,
            backButton
        ]);

        rootPanel.Controls.Add(registerCard);
        Controls.Add(rootPanel);
        Controls.Add(headerPanel);

        rootPanel.Layout += (_, _) => CenterCard();

        ResumeLayout(false);
        CenterCard();
    }

    private void CenterCard()
    {
        registerCard.Left = (rootPanel.ClientSize.Width - registerCard.Width) / 2;
        registerCard.Top = (rootPanel.ClientSize.Height - registerCard.Height) / 2;
    }
}