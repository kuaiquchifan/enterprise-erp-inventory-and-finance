namespace myclient.Views.Modules;

/// <summary>
/// 系统管理页面：用户、角色及权限管理。
/// </summary>
public  class SystemManagementPage : UserControl
{
    private readonly FlowLayoutPanel _groupNavigation;
    private readonly Panel _detailHost;
    private readonly Dictionary<string, Control> _groupPages = new();
    private Button? _selectedGroupButton;

    private static readonly SystemSummary[] Summaries =
    [
        new("系统用户", "128", "启用用户 121 人", "#5B9EEB"),
        new("系统角色", "12", "已分配权限角色 10 个", "#4AB0A5"),
        new("权限资源", "86", "菜单、按钮及数据权限", "#8B7EE8"),
        new("今日登录", "46", "异常登录 3 次", "#E39A55")
    ];

    private static readonly SystemGroup[] Groups =
    [
        new(
            "用户管理",
            "#5B9EEB",
            "用户账号、状态及登录记录管理",
            [
                new(
                    "用户列表",
                    "查看系统用户、所属部门和角色信息",
                    "用户总数",
                    "128",
                    [
                        new("启用用户", "121"),
                        new("停用用户", "7"),
                        new("本月新增", "16")
                    ],
                    [82, 88, 96, 101, 107, 118, 128],
                    ["系统管理员登录", "新增销售主管账号", "更新用户角色"]),

                new(
                    "用户新增",
                    "统计用户创建及账号初始配置情况",
                    "本月新增",
                    "16",
                    [
                        new("待配置角色", "3"),
                        new("已发送账号", "13"),
                        new("未完成资料", "2")
                    ],
                    [2, 4, 3, 7, 9, 12, 16],
                    ["新增财务专员账号", "创建采购助理账号", "发送登录信息"]),

                new(
                    "用户状态管理",
                    "管理用户启用、停用、锁定及异常状态",
                    "异常账号",
                    "3",
                    [
                        new("启用账号", "121"),
                        new("停用账号", "7"),
                        new("锁定账号", "3")
                    ],
                    [1, 0, 2, 1, 4, 2, 3],
                    ["解锁库存管理员", "停用离职用户", "启用测试用户"]),

                new(
                    "登录历史",
                    "查看用户登录时间、设备及登录结果",
                    "今日登录",
                    "46",
                    [
                        new("登录成功", "43"),
                        new("登录失败", "3"),
                        new("活跃用户", "38")
                    ],
                    [18, 27, 22, 35, 39, 42, 46],
                    ["46 次登录记录", "3 次异常登录", "最近登录 2 分钟前"])
            ]),

        new(
            "角色管理",
            "#4AB0A5",
            "系统角色及角色关联关系管理",
            [
                new(
                    "角色列表",
                    "查看角色状态、类型及关联用户",
                    "系统角色",
                    "12",
                    [
                        new("系统角色", "4"),
                        new("业务角色", "8"),
                        new("停用角色", "1")
                    ],
                    [5, 6, 8, 9, 9, 11, 12],
                    ["采购主管角色", "财务人员角色", "仓库管理员角色"]),

                new(
                    "角色权限分配",
                    "为角色配置菜单、按钮、数据和字段权限",
                    "已配置角色",
                    "11",
                    [
                        new("菜单权限", "24"),
                        new("功能权限", "38"),
                        new("数据权限", "24")
                    ],
                    [42, 48, 56, 61, 68, 75, 86],
                    ["更新销售主管权限", "调整仓库权限", "审核财务角色权限"]),

                new(
                    "角色用户管理",
                    "管理角色与用户之间的关联关系",
                    "关联用户",
                    "128",
                    [
                        new("单角色用户", "92"),
                        new("多角色用户", "36"),
                        new("未分配角色", "0")
                    ],
                    [80, 91, 96, 105, 111, 120, 128],
                    ["采购员增加采购主管角色", "财务角色关联 12 人", "仓库角色关联 18 人"])
            ]),

        new(
            "权限管理",
            "#8B7EE8",
            "菜单、按钮、数据及字段级权限管理",
            [
                new(
                    "菜单权限",
                    "控制用户可以访问的业务菜单",
                    "菜单权限",
                    "24",
                    [
                        new("一级菜单", "7"),
                        new("二级菜单", "17"),
                        new("已隐藏菜单", "2")
                    ],
                    [12, 15, 17, 19, 21, 23, 24],
                    ["开放报表管理菜单", "隐藏测试菜单", "调整菜单排序"]),

                new(
                    "按钮权限",
                    "控制新增、编辑、删除、审核等按钮权限",
                    "按钮权限",
                    "38",
                    [
                        new("查询按钮", "12"),
                        new("编辑按钮", "16"),
                        new("审核按钮", "10")
                    ],
                    [18, 22, 25, 29, 32, 35, 38],
                    ["新增导出权限", "配置删除权限", "更新审批权限"]),

                new(
                    "数据权限",
                    "按照公司、部门、人员或自定义条件限制数据",
                    "数据权限",
                    "24",
                    [
                        new("全部数据", "4"),
                        new("部门数据", "14"),
                        new("本人数据", "6")
                    ],
                    [10, 12, 14, 17, 20, 22, 24],
                    ["销售部门只看本部门数据", "财务可查看公司数据", "仓管可查看本人数据"]),

                new(
                    "字段权限",
                    "控制敏感字段的查看和编辑范围",
                    "字段权限",
                    "18",
                    [
                        new("只读字段", "8"),
                        new("隐藏字段", "6"),
                        new("脱敏字段", "4")
                    ],
                    [6, 8, 10, 13, 15, 16, 18],
                    ["隐藏成本价格字段", "手机号脱敏显示", "银行卡号仅管理员可见"])
            ])
    ];

    public SystemManagementPage()
    {
        Dock = DockStyle.Fill;
        BackColor = Color.FromArgb(244, 247, 252);

        SetStyle(
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.UserPaint,
            true);

        UpdateStyles();
        SuspendLayout();

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Margin = new Padding(0),
            Padding = new Padding(0),
            BackColor = Color.FromArgb(244, 247, 252)
        };

        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 148));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 64));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        root.Controls.Add(CreateSummaryPanel(), 0, 0);

        _groupNavigation = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            AutoScroll = true,
            Margin = new Padding(0),
            Padding = new Padding(0, 4, 0, 10),
            BackColor = Color.Transparent
        };

        foreach (var group in Groups)
        {
            var button = CreateNavigationButton(group);
            button.Click += (_, _) => ShowGroup(group, button);
            _groupNavigation.Controls.Add(button);
        }

        root.Controls.Add(_groupNavigation, 0, 1);

        _detailHost = new Panel
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            BackColor = Color.FromArgb(244, 247, 252)
        };

        root.Controls.Add(_detailHost, 0, 2);
        Controls.Add(root);

        ShowGroup(Groups[0]);
        ResumeLayout(false);
    }

    private static Control CreateSummaryPanel()
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = Summaries.Length,
            RowCount = 1,
            Margin = new Padding(0),
            Padding = new Padding(0, 0, 0, 12)
        };

        for (var index = 0; index < Summaries.Length; index++)
        {
            panel.ColumnStyles.Add(new ColumnStyle(
                SizeType.Percent,
                100f / Summaries.Length));

            panel.Controls.Add(
                CreateSummaryCard(Summaries[index]),
                index,
                0);
        }

        return panel;
    }

    private static Panel CreateSummaryCard(SystemSummary summary)
    {
        var accent = ColorTranslator.FromHtml(summary.AccentColor);

        var card = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Margin = new Padding(0, 0, 12, 0),
            Padding = new Padding(16)
        };

        card.Paint += (_, e) => DrawBorder(e.Graphics, card.ClientRectangle);

        var accentBar = new Panel
        {
            Dock = DockStyle.Left,
            Width = 5,
            BackColor = accent
        };

        var body = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(12, 0, 0, 0)
        };

        var title = new Label
        {
            Text = summary.Title,
            Dock = DockStyle.Top,
            Height = 28,
            ForeColor = Color.FromArgb(112, 124, 143),
            Font = CreateFont(10),
            TextAlign = ContentAlignment.MiddleLeft
        };

        var value = new Label
        {
            Text = summary.Value,
            Dock = DockStyle.Top,
            Height = 44,
            ForeColor = Color.FromArgb(28, 45, 75),
            Font = CreateFont(20, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft
        };

        var detail = new Label
        {
            Text = summary.Description,
            Dock = DockStyle.Fill,
            ForeColor = accent,
            Font = CreateFont(9),
            TextAlign = ContentAlignment.MiddleLeft
        };

        body.Controls.Add(detail);
        body.Controls.Add(value);
        body.Controls.Add(title);
        card.Controls.Add(body);
        card.Controls.Add(accentBar);

        return card;
    }

    private static Button CreateNavigationButton(SystemGroup group)
    {
        var button = new Button
        {
            Text = group.Title,
            Width = 146,
            Height = 42,
            FlatStyle = FlatStyle.Flat,
            Margin = new Padding(0, 0, 10, 0),
            BackColor = Color.White,
            ForeColor = Color.FromArgb(72, 88, 112),
            Font = CreateFont(10, FontStyle.Bold),
            Tag = group,
            Cursor = Cursors.Hand
        };

        button.FlatAppearance.BorderSize = 1;
        button.FlatAppearance.BorderColor = Color.FromArgb(220, 227, 237);

        return button;
    }

    private void ShowGroup(
        SystemGroup group,
        Button? button = null)
    {
        button ??= _groupNavigation.Controls
            .OfType<Button>()
            .FirstOrDefault(item =>
                item.Tag is SystemGroup value &&
                value.Title == group.Title);

        SetSelectedGroupButton(button);

        _detailHost.SuspendLayout();

        try
        {
            if (!_groupPages.TryGetValue(group.Title, out var page))
            {
                page = new SystemGroupPage(group)
                {
                    Dock = DockStyle.Fill,
                    Visible = false
                };

                _detailHost.Controls.Add(page);
                _groupPages.Add(group.Title, page);
            }

            foreach (Control control in _detailHost.Controls)
                control.Visible = ReferenceEquals(control, page);

            page.BringToFront();
        }
        finally
        {
            _detailHost.ResumeLayout(true);
        }
    }

    private void SetSelectedGroupButton(Button? button)
    {
        if (_selectedGroupButton is not null)
        {
            _selectedGroupButton.BackColor = Color.White;
            _selectedGroupButton.ForeColor = Color.FromArgb(72, 88, 112);
            _selectedGroupButton.FlatAppearance.BorderColor =
                Color.FromArgb(220, 227, 237);
        }

        if (button?.Tag is not SystemGroup group)
            return;

        var accent = ColorTranslator.FromHtml(group.AccentColor);

        button.BackColor = accent;
        button.ForeColor = Color.White;
        button.FlatAppearance.BorderColor = accent;

        _selectedGroupButton = button;
    }

    private static Font CreateFont(
        float size,
        FontStyle style = FontStyle.Regular) =>
        new("Microsoft YaHei UI", size, style);

    private static void DrawBorder(Graphics graphics, Rectangle bounds)
    {
        using var pen = new Pen(Color.FromArgb(224, 230, 239));

        bounds.Width = Math.Max(0, bounds.Width - 1);
        bounds.Height = Math.Max(0, bounds.Height - 1);
        graphics.DrawRectangle(pen, bounds);
    }

    private  class SystemGroupPage : UserControl
    {
        private readonly SystemGroup _group;
        private readonly FlowLayoutPanel _itemNavigation;
        private readonly Panel _detailHost;
        private readonly Dictionary<string, Control> _itemPages = new();
        private Button? _selectedItemButton;

        public SystemGroupPage(SystemGroup group)
        {
            _group = group;

            Dock = DockStyle.Fill;
            BackColor = Color.FromArgb(244, 247, 252);

            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Margin = new Padding(0)
            };

            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 74));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            root.Controls.Add(CreateHeader(group), 0, 0);

            _itemNavigation = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                WrapContents = false,
                AutoScroll = true,
                FlowDirection = FlowDirection.LeftToRight,
                Padding = new Padding(0, 2, 0, 8),
                Margin = new Padding(0)
            };

            foreach (var item in group.Items)
            {
                var button = CreateItemButton(item);
                button.Click += (_, _) => ShowItem(item, button);
                _itemNavigation.Controls.Add(button);
            }

            root.Controls.Add(_itemNavigation, 0, 1);

            _detailHost = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0)
            };

            root.Controls.Add(_detailHost, 0, 2);
            Controls.Add(root);

            ShowItem(group.Items[0]);
        }

        private static Control CreateHeader(SystemGroup group)
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(0, 0, 0, 10),
                Padding = new Padding(16, 8, 16, 8)
            };

            panel.Paint += (_, e) =>
                DrawBorder(e.Graphics, panel.ClientRectangle);

            var title = new Label
            {
                Text = group.Title,
                Dock = DockStyle.Top,
                Height = 36,
                ForeColor = Color.FromArgb(28, 45, 75),
                Font = CreateFont(13, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };

            panel.Controls.Add(title);

            return panel;
        }

        private static Button CreateItemButton(SystemItem item)
        {
            var button = new Button
            {
                Text = item.Name,
                Width = 142,
                Height = 40,
                FlatStyle = FlatStyle.Flat,
                Margin = new Padding(0, 0, 8, 0),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(72, 88, 112),
                Font = CreateFont(9, FontStyle.Bold),
                Tag = item,
                Cursor = Cursors.Hand
            };

            button.FlatAppearance.BorderSize = 1;
            button.FlatAppearance.BorderColor =
                Color.FromArgb(220, 227, 237);

            return button;
        }

        private void ShowItem(SystemItem item, Button? button = null)
        {
            button ??= _itemNavigation.Controls
                .OfType<Button>()
                .FirstOrDefault(control =>
                    control.Tag is SystemItem value &&
                    value.Name == item.Name);

            SetSelectedItemButton(button);

            _detailHost.SuspendLayout();

            try
            {
                if (!_itemPages.TryGetValue(item.Name, out var page))
                {
                    page = CreateItemDetail(_group, item);
                    page.Visible = false;
                    _detailHost.Controls.Add(page);
                    _itemPages.Add(item.Name, page);
                }

                foreach (Control control in _detailHost.Controls)
                    control.Visible = ReferenceEquals(control, page);

                page.BringToFront();
            }
            finally
            {
                _detailHost.ResumeLayout(true);
            }
        }

        private void SetSelectedItemButton(Button? button)
        {
            if (_selectedItemButton is not null)
            {
                _selectedItemButton.BackColor = Color.White;
                _selectedItemButton.ForeColor =
                    Color.FromArgb(72, 88, 112);
            }

            if (button is null)
                return;

            var accent = ColorTranslator.FromHtml(_group.AccentColor);

            button.BackColor = accent;
            button.ForeColor = Color.White;
            button.FlatAppearance.BorderColor = accent;

            _selectedItemButton = button;
        }
    }






    private static Control CreateItemDetail(
    SystemGroup group,
    SystemItem item)
    {
        var accent = ColorTranslator.FromHtml(group.AccentColor);

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Margin = new Padding(0),
            Padding = new Padding(0)
        };

        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 126));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        root.Controls.Add(
            CreateMetricPanel(item, accent),
            0,
            0);

        root.Controls.Add(
            CreateOperationWorkspace(item, accent),
            0,
            1);

        return root;
    }

    private static Control CreateMetricPanel(
    SystemItem item,
    Color accent)
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = item.Metrics.Length + 1,
            RowCount = 1,
            Margin = new Padding(0),
            Padding = new Padding(0, 0, 0, 10)
        };

        for (var index = 0; index < panel.ColumnCount; index++)
        {
            panel.ColumnStyles.Add(
                new ColumnStyle(
                    SizeType.Percent,
                    100f / panel.ColumnCount));
        }

        panel.Controls.Add(
            CreateMetricCard(
                item.MainMetricName,
                item.MainMetricValue,
                accent),
            0,
            0);

        for (var index = 0; index < item.Metrics.Length; index++)
        {
            panel.Controls.Add(
                CreateMetricCard(
                    item.Metrics[index].Name,
                    item.Metrics[index].Value,
                    accent),
                index + 1,
                0);
        }

        return panel;
    }

    private static Control CreateMetricCard(
        string title,
        string value,
        Color accent)
    {
        var card = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Margin = new Padding(0, 0, 10, 0),
            Padding = new Padding(14)
        };

        card.Paint += (_, e) =>
            DrawBorder(e.Graphics, card.ClientRectangle);

        var titleLabel = new Label
        {
            Text = title,
            Dock = DockStyle.Top,
            Height = 30,
            ForeColor = Color.FromArgb(72, 88, 112),
            Font = CreateFont(9),
            TextAlign = ContentAlignment.MiddleLeft
        };

        var valueLabel = new Label
        {
            Text = value,
            Dock = DockStyle.Fill,
            ForeColor = accent,
            Font = CreateFont(17, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft
        };

        card.Controls.Add(valueLabel);
        card.Controls.Add(titleLabel);

        return card;
    }

    private static Control CreateOperationWorkspace(
        SystemItem item,
        Color accent)
    {
        var card = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Margin = new Padding(0, 0, 10, 0),
            Padding = new Padding(16)
        };

        card.Paint += (_, e) =>
            DrawBorder(e.Graphics, card.ClientRectangle);

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Margin = new Padding(0),
            Padding = new Padding(0)
        };

        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var header = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Margin = new Padding(0)
        };

        header.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 100));
        header.ColumnStyles.Add(
            new ColumnStyle(SizeType.AutoSize));

        var titlePanel = new Panel
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(0)
        };

        var title = new Label
        {
            Text = item.Name,
            Dock = DockStyle.Top,
            Height = 30,
            ForeColor = Color.FromArgb(28, 45, 75),
            Font = CreateFont(12, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft
        };

        var description = new Label
        {
            Text = item.Description,
            Dock = DockStyle.Fill,
            ForeColor = Color.FromArgb(112, 124, 143),
            Font = CreateFont(9),
            TextAlign = ContentAlignment.MiddleLeft
        };

        titlePanel.Controls.Add(description);
        titlePanel.Controls.Add(title);

        header.Controls.Add(titlePanel, 0, 0);
        header.Controls.Add(
            CreateOperationToolbar(item, accent),
            1,
            0);

        root.Controls.Add(header, 0, 0);

        Control content;

        if (item.Name == "用户列表")
        {
            content = CreateSystemUserTable(accent);
        }
        else
        {
            content = CreateOperationOverview(item, accent);
        }

        root.Controls.Add(content, 0, 1);
        card.Controls.Add(root);

        return card;
    }

    private static Control CreateOperationToolbar(
        SystemItem item,
        Color accent)
    {
        var toolbar = new FlowLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Margin = new Padding(0),
            Padding = new Padding(0, 10, 0, 0),
            BackColor = Color.Transparent
        };

        foreach (var operation in GetOperations(item.Name))
        {
            toolbar.Controls.Add(
                CreateOperationButton(
                    operation,
                    accent,
                    item.Name));
        }

        return toolbar;
    }

    private static Button CreateOperationButton(
        string operation,
        Color accent,
        string itemName)
    {
        var button = new Button
        {
            Text = operation,
            AutoSize = true,
            Height = 36,
            MinimumSize = new Size(82, 36),
            FlatStyle = FlatStyle.Flat,
            Margin = new Padding(0, 0, 8, 0),
            Padding = new Padding(12, 4, 12, 4),
            BackColor = Color.White,
            ForeColor = accent,
            Font = CreateFont(9, FontStyle.Bold),
            Cursor = Cursors.Hand
        };

        button.FlatAppearance.BorderSize = 1;
        button.FlatAppearance.BorderColor = accent;

        button.MouseEnter += (_, _) =>
        {
            button.BackColor = accent;
            button.ForeColor = Color.White;
        };

        button.MouseLeave += (_, _) =>
        {
            button.BackColor = Color.White;
            button.ForeColor = accent;
        };

        button.Click += (_, _) =>
            HandleOperation(itemName, operation);

        return button;
    }

    private static string[] GetOperations(string itemName)
    {
        return itemName switch
        {
            "用户列表" =>
            [
                "新增用户",
                "编辑用户",
                "启用/停用",
                "重置密码",
                "分配角色",
                "导出"
            ],

            "用户新增" =>
            [
                "新增用户",
                "批量导入",
                "配置角色",
                "发送账号"
            ],

            "用户状态管理" =>
            [
                "启用账号",
                "停用账号",
                "锁定账号",
                "解锁账号",
                "批量更新"
            ],

            "登录历史" =>
            [
                "查询记录",
                "异常登录",
                "设备详情",
                "导出记录"
            ],

            "角色列表" =>
            [
                "新增角色",
                "编辑角色",
                "启用/停用",
                "复制角色",
                "删除角色"
            ],

            "角色权限分配" =>
            [
                "分配菜单",
                "分配按钮",
                "分配数据",
                "复制权限",
                "保存配置"
            ],

            "角色用户管理" =>
            [
                "关联用户",
                "移除用户",
                "批量关联",
                "复制关系",
                "导出关联"
            ],

            "菜单权限" =>
            [
                "新增菜单",
                "编辑菜单",
                "调整排序",
                "隐藏菜单",
                "权限测试"
            ],

            "按钮权限" =>
            [
                "新增权限",
                "编辑权限",
                "分配权限",
                "按钮测试",
                "权限同步"
            ],

            "数据权限" =>
            [
                "新增规则",
                "配置范围",
                "部门授权",
                "人员授权",
                "权限测试"
            ],

            "字段权限" =>
            [
                "新增规则",
                "隐藏字段",
                "字段脱敏",
                "只读设置",
                "权限测试"
            ],

            _ =>
            [
                "新增",
                "编辑",
                "删除",
                "导出"
            ]
        };
    }

    private static void HandleOperation(
        string itemName,
        string operation)
    {
        // 在这里接入实际业务逻辑、对话框或页面跳转。
        MessageBox.Show(
            $"模块：{itemName}\n操作：{operation}\n\n请在此处接入实际业务处理。",
            "系统管理",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    private static Control CreateOperationOverview(
        SystemItem item,
        Color accent)
    {
        var panel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            Margin = new Padding(0),
            Padding = new Padding(12, 14, 12, 12),
            BackColor = Color.FromArgb(248, 250, 253)
        };

        var description = new Label
        {
            Text = $"请通过上方操作按钮管理“{item.Name}”。",
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 12),
            ForeColor = Color.FromArgb(72, 88, 112),
            Font = CreateFont(10)
        };

        panel.Controls.Add(description);

        foreach (var activity in item.Activities)
        {
            panel.Controls.Add(
                CreateOperationHint(activity, accent));
        }

        panel.ClientSizeChanged += (_, _) =>
        {
            foreach (var control in panel.Controls)
            {
                if (control is Panel row)
                {
                    row.Width = Math.Max(
                        260,
                        panel.ClientSize.Width - 28);
                }
            }
        };

        return panel;
    }

    private static Panel CreateOperationHint(
        string text,
        Color accent)
    {
        var row = new Panel
        {
            Height = 48,
            Width = 400,
            Margin = new Padding(0, 0, 0, 8),
            Padding = new Padding(12),
            BackColor = Color.White
        };

        row.Paint += (_, e) =>
            DrawBorder(e.Graphics, row.ClientRectangle);

        var accentPanel = new Panel
        {
            Dock = DockStyle.Left,
            Width = 4,
            BackColor = accent
        };

        var label = new Label
        {
            Text = text,
            Dock = DockStyle.Fill,
            ForeColor = Color.FromArgb(45, 60, 82),
            Font = CreateFont(9),
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(12, 0, 0, 0)
        };

        row.Controls.Add(label);
        row.Controls.Add(accentPanel);

        return row;
    }

    private static DataGridView CreateSystemUserTable(
        Color accent)
    {
        var table = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            AutoGenerateColumns = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.None,
            CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
            ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.None,
            GridColor = Color.FromArgb(230, 235, 242),
            RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            Margin = new Padding(0, 8, 0, 0)
        };

        table.EnableHeadersVisualStyles = false;
        table.ColumnHeadersHeight = 40;
        table.ColumnHeadersDefaultCellStyle.BackColor =
            Color.FromArgb(244, 247, 252);
        table.ColumnHeadersDefaultCellStyle.ForeColor =
            Color.FromArgb(72, 88, 112);
        table.ColumnHeadersDefaultCellStyle.Font =
            CreateFont(9, FontStyle.Bold);
        table.ColumnHeadersDefaultCellStyle.Alignment =
            DataGridViewContentAlignment.MiddleLeft;

        table.DefaultCellStyle.BackColor = Color.White;
        table.DefaultCellStyle.ForeColor =
            Color.FromArgb(45, 60, 82);
        table.DefaultCellStyle.Font = CreateFont(9);
        table.DefaultCellStyle.SelectionBackColor =
            Color.FromArgb(232, 241, 252);
        table.DefaultCellStyle.SelectionForeColor =
            Color.FromArgb(28, 45, 75);
        table.DefaultCellStyle.Padding = new Padding(6, 0, 6, 0);

        table.AlternatingRowsDefaultCellStyle.BackColor =
            Color.FromArgb(250, 252, 255);
        table.RowTemplate.Height = 42;

        table.Columns.AddRange(
        [
            CreateTextColumn("用户名", "UserName"),
            CreateTextColumn("姓名", "DisplayName"),
            CreateTextColumn("所属部门", "Department"),
            CreateTextColumn("系统角色", "Role"),
            CreateTextColumn("账号状态", "Status"),
            CreateTextColumn("最后登录时间", "LastLogin"),
            CreateTextColumn("登录设备", "Device")
        ]);

        AddUserRow(
            table,
            "admin",
            "系统管理员",
            "信息技术部",
            "系统管理员",
            "启用",
            "2026-12-02 09:42",
            "Windows");

        AddUserRow(
            table,
            "sales.manager",
            "张销售",
            "销售部",
            "销售主管",
            "启用",
            "2026-12-02 09:18",
            "Windows");

        AddUserRow(
            table,
            "finance.01",
            "李财务",
            "财务部",
            "财务人员",
            "启用",
            "2026-12-02 08:56",
            "Windows");

        AddUserRow(
            table,
            "warehouse.01",
            "王仓管",
            "仓储部",
            "仓库管理员",
            "启用",
            "2026-12-02 08:32",
            "Web");

        AddUserRow(
            table,
            "purchase.01",
            "赵采购",
            "采购部",
            "采购主管",
            "停用",
            "2026-11-29 17:40",
            "Web");

        table.CellFormatting += (_, e) =>
        {
            if (e.ColumnIndex < 0 ||
                table.Columns[e.ColumnIndex].Name != "Status" ||
                e.Value is not string status)
            {
                return;
            }

            var cell = table.Rows[e.RowIndex]
                .Cells[e.ColumnIndex];

            if (status == "启用")
            {
                cell.Style.ForeColor =
                    Color.FromArgb(62, 155, 106);
                cell.Style.Font =
                    CreateFont(9, FontStyle.Bold);
            }
            else
            {
                cell.Style.ForeColor =
                    Color.FromArgb(214, 109, 124);
                cell.Style.Font =
                    CreateFont(9, FontStyle.Bold);
            }
        };

        return table;
    }

    private static DataGridViewTextBoxColumn CreateTextColumn(
        string header,
        string name)
    {
        return new DataGridViewTextBoxColumn
        {
            HeaderText = header,
            Name = name,
            ReadOnly = true
        };
    }

    private static void AddUserRow(
        DataGridView table,
        string userName,
        string displayName,
        string department,
        string role,
        string status,
        string lastLogin,
        string device)
    {
        var rowIndex = table.Rows.Add(
            userName,
            displayName,
            department,
            role,
            status,
            lastLogin,
            device);

        table.Rows[rowIndex].Tag = userName;
    }

    private  record SystemSummary(
        string Title,
        string Value,
        string Description,
        string AccentColor);

    private  record SystemMetric(
        string Name,
        string Value);

    private  record SystemItem(
        string Name,
        string Description,
        string MainMetricName,
        string MainMetricValue,
        SystemMetric[] Metrics,
        int[] Trend,
        string[] Activities);

    private  record SystemGroup(
        string Title,
        string AccentColor,
        string Description,
        SystemItem[] Items);
}