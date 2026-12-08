using System.Drawing.Drawing2D;

namespace myclient.Views.Modules;

/// <summary>
/// 销售管理汇总与业务模块页面。
/// 顶部展示整体经营状况，下方展示各业务子模块图表。
/// </summary>
public  class SalesManagementPage : UserControl
{
    private readonly FlowLayoutPanel _navigationPanel;
    private readonly Panel _detailHost;
    private Button? _selectedButton;
    private readonly Dictionary<string, Control> _detailPages = new();

    private static readonly SalesSummary[] Summaries =
    [
        new("本月销售金额", "￥3,286,800", "较上月增长 18.6%", "#5B9EEB"),
        new("销售订单", "268 单", "其中 42 单待审批", "#4AB0A5"),
        new("待出库订单", "56 单", "8 单已临近交期", "#E39A55"),
        new("应收账款", "￥926,500", "逾期金额 ￥126,300", "#D66D7C")
    ];

    private static readonly SalesGroup[] Groups =
    [
        new(
            "销售报价",
            "#5B9EEB",
            "报价、询价及报价记录统计",
            [
                new("客户询价", 86, "处理中 18"),
                new("销售报价单", 72, "已发送 56"),
                new("报价记录", 234, "本月新增 62")
            ]),

        new(
            "销售订单",
            "#4AB0A5",
            "销售订单审批、执行与变更情况",
            [
                new("销售订单管理", 268, "执行中 126"),
                new("销售订单审批", 42, "紧急审批 8"),
                new("销售订单跟踪", 186, "正常执行 165"),
                new("销售订单变更", 35, "待确认 12")
            ]),

        new(
            "销售发货",
            "#8B7EE8",
            "发货计划、发货单及物流执行情况",
            [
                new("发货计划", 96, "本周计划 28"),
                new("销售发货单", 182, "已发货 156"),
                new("物流跟踪", 156, "运输中 38")
            ]),

        new(
            "销售出库",
            "#E39A55",
            "销售出库、待出库订单及出库记录",
            [
                new("销售出库单", 182, "今日出库 16"),
                new("待出库订单", 56, "临近逾期 8"),
                new("出库记录", 426, "本月新增 168")
            ]),

        new(
            "销售退货",
            "#D66D7C",
            "退货申请、退货单及退货入库情况",
            [
                new("退货申请", 32, "待审核 12"),
                new("销售退货单", 26, "待处理 8"),
                new("退货入库", 21, "今日入库 5")
            ]),

        new(
            "销售对账",
            "#4F9CA8",
            "客户对账、发票与销售差异处理",
            [
                new("客户对账单", 128, "待确认 24"),
                new("销售发票", 286, "待开票 36"),
                new("销售差异处理", 18, "处理中 7")
            ]),

        new(
            "销售收款",
            "#5AA66F",
            "收款登记、应收账款与客户预收款",
            [
                new("收款登记", 186, "本月收款 82"),
                new("应收账款", 926500, "逾期 126300"),
                new("客户预收款", 268600, "客户数 46"),
                new("逾期账款", 126300, "逾期客户 18")
            ])
    ];

    public SalesManagementPage()
    {
        Dock = DockStyle.Fill;
        BackColor = Color.FromArgb(244, 247, 252);

        SetStyle(
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.UserPaint,
            true);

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

        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 172));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        root.Controls.Add(CreateSummaryPanel(), 0, 0);

        _navigationPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            WrapContents = false,
            FlowDirection = FlowDirection.LeftToRight,
            BackColor = Color.Transparent,
            Margin = new Padding(0),
            Padding = new Padding(0, 4, 0, 8)
        };

        foreach (var group in Groups)
        {
            var button = CreateNavigationButton(group);
            button.Click += (_, _) => ShowGroup(group, button);
            _navigationPanel.Controls.Add(button);
        }

        root.Controls.Add(_navigationPanel, 0, 1);

        _detailHost = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(244, 247, 252),
            Margin = new Padding(0),
            Padding = new Padding(0)
        };

        root.Controls.Add(_detailHost, 0, 2);
        Controls.Add(root);

        ShowGroup(Groups[1]);

        ResumeLayout(false);
    }

    private Control CreateSummaryPanel()
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = Summaries.Length,
            RowCount = 1,
            Margin = new Padding(0),
            Padding = new Padding(0, 0, 0, 12)
        };

        for (var i = 0; i < Summaries.Length; i++)
        {
            panel.ColumnStyles.Add(
                new ColumnStyle(
                    SizeType.Percent,
                    100f / Summaries.Length));

            panel.Controls.Add(CreateSummaryCard(Summaries[i]), i, 0);
        }

        return panel;
    }

    private static Control CreateSummaryCard(SalesSummary item)
    {
        var accent = ColorTranslator.FromHtml(item.AccentColor);

        var card = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Margin = new Padding(0, 0, 12, 0),
            Padding = new Padding(16)
        };

        card.Paint += (_, e) =>
            DrawBorder(e.Graphics, card.ClientRectangle);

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

        body.Controls.Add(new Label
        {
            Text = item.Title,
            Dock = DockStyle.Top,
            Height = 32,
            ForeColor = Color.FromArgb(112, 124, 143),
            Font = CreateFont(10),
            TextAlign = ContentAlignment.MiddleLeft
        });

        body.Controls.Add(new Label
        {
            Text = item.Value,
            Dock = DockStyle.Top,
            Height = 52,
            ForeColor = Color.FromArgb(28, 45, 75),
            Font = CreateFont(18, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft
        });

        body.Controls.Add(new Label
        {
            Text = item.Description,
            Dock = DockStyle.Fill,
            ForeColor = accent,
            Font = CreateFont(9),
            TextAlign = ContentAlignment.MiddleLeft
        });

        card.Controls.Add(body);
        card.Controls.Add(accentBar);

        return card;
    }

    private static Button CreateNavigationButton(SalesGroup group)
    {
        var button = new Button
        {
            Text = group.Title,
            Width = 126,
            Height = 40,
            FlatStyle = FlatStyle.Flat,
            Margin = new Padding(0, 0, 10, 0),
            BackColor = Color.White,
            ForeColor = Color.FromArgb(72, 88, 112),
            Font = CreateFont(10, FontStyle.Bold),
            Tag = group,
            Cursor = Cursors.Hand
        };

        button.FlatAppearance.BorderColor =
            Color.FromArgb(220, 227, 237);
        button.FlatAppearance.BorderSize = 1;

        return button;
    }

    private void ShowGroup(
        SalesGroup group,
        Button? button = null)
    {
        button ??= _navigationPanel.Controls
            .OfType<Button>()
            .FirstOrDefault(
                item =>
                    item.Tag is SalesGroup salesGroup &&
                    salesGroup.Title == group.Title);

        SetSelectedButton(button);

        _detailHost.SuspendLayout();

        try
        {
            // 首次进入时创建，之后始终复用
            if (!_detailPages.TryGetValue(
                    group.Title,
                    out var detailPage))
            {
                detailPage = CreateGroupDetail(group);
                detailPage.Dock = DockStyle.Fill;
                detailPage.Visible = false;

                _detailHost.Controls.Add(detailPage);
                _detailPages.Add(group.Title, detailPage);
            }

            // 不清除、不销毁，只切换显示状态
            foreach (Control page in _detailHost.Controls)
                page.Visible = ReferenceEquals(page, detailPage);

            detailPage.BringToFront();
        }
        finally
        {
            _detailHost.ResumeLayout(performLayout: true);
        }
    }

    private void SetSelectedButton(Button? button)
    {
        if (_selectedButton is not null)
        {
            _selectedButton.BackColor = Color.White;
            _selectedButton.ForeColor =
                Color.FromArgb(72, 88, 112);
            _selectedButton.FlatAppearance.BorderColor =
                Color.FromArgb(220, 227, 237);
        }

        if (button is null)
            return;

        var group = (SalesGroup)button.Tag!;
        var accent = ColorTranslator.FromHtml(group.AccentColor);

        button.BackColor = accent;
        button.ForeColor = Color.White;
        button.FlatAppearance.BorderColor = accent;

        _selectedButton = button;
    }

    private static Control CreateGroupDetail(SalesGroup group)
    {
        var accent = ColorTranslator.FromHtml(group.AccentColor);

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 3,
            Margin = new Padding(0),
            Padding = new Padding(0, 0, 0, 8),
            AutoScroll = true
        };

        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34));

        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 88));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 130));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 330));

        var header = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(16, 8, 16, 8),
            BackColor = Color.White,
            Margin = new Padding(0, 0, 12, 10)
        };

        header.Controls.Add(new Label
        {
            Text = group.Title,
            Dock = DockStyle.Top,
            Height = 36,
            AutoSize = false,
            AutoEllipsis = false,
            ForeColor = Color.FromArgb(28, 45, 75),
            Font = CreateFont(14, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft
        });

        root.Controls.Add(header, 0, 0);
        root.SetColumnSpan(header, 2);

        var itemCards = CreateItemCards(group);
        root.Controls.Add(itemCards, 0, 1);
        root.SetColumnSpan(itemCards, 2);

        var lineCard = CreateChartCard(
            $"{group.Title}业务量对比",
            "当前各业务子项数据对比",
            CreateBarChart(group.Items, accent));

        var statusCard = CreateChartCard(
            $"{group.Title}处理状态",
            "已完成、处理中和待处理业务分布",
            CreateDonutChart(group.Items, accent));

        root.Controls.Add(lineCard, 0, 2);
        root.Controls.Add(statusCard, 1, 2);

        return root;
    }

    private static Control CreateItemCards(SalesGroup group)
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = group.Items.Length,
            RowCount = 1,
            Margin = new Padding(0),
            Padding = new Padding(0, 0, 0, 10)
        };

        var accent = ColorTranslator.FromHtml(group.AccentColor);

        for (var i = 0; i < group.Items.Length; i++)
        {
            panel.ColumnStyles.Add(
                new ColumnStyle(
                    SizeType.Percent,
                    100f / group.Items.Length));

            var item = group.Items[i];

            var card = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(0, 0, 12, 0),
                Padding = new Padding(14)
            };

            card.Paint += (_, e) =>
                DrawBorder(e.Graphics, card.ClientRectangle);

            card.Controls.Add(new Label
            {
                Text = item.Name,
                Dock = DockStyle.Top,
                Height = 28,
                ForeColor = Color.FromArgb(112, 124, 143),
                Font = CreateFont(9),
                TextAlign = ContentAlignment.MiddleLeft
            });

            card.Controls.Add(new Label
            {
                Text = item.Value.ToString("N0"),
                Dock = DockStyle.Top,
                Height = 40,
                ForeColor = accent,
                Font = CreateFont(16, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            });

            card.Controls.Add(new Label
            {
                Text = item.Description,
                Dock = DockStyle.Fill,
                ForeColor = Color.FromArgb(72, 88, 112),
                Font = CreateFont(8.5f),
                TextAlign = ContentAlignment.MiddleLeft
            });

            panel.Controls.Add(card, i, 0);
        }

        return panel;
    }

    private static Control CreateChartCard(
        string title,
        string description,
        Control chart)
    {
        var card = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Margin = new Padding(0, 0, 12, 0),
            Padding = new Padding(16)
        };

        card.Paint += (_, e) =>
            DrawBorder(e.Graphics, card.ClientRectangle);

        var titleLabel = new Label
        {
            Text = title,
            Dock = DockStyle.Top,
            Height = 30,
            ForeColor = Color.FromArgb(28, 45, 75),
            Font = CreateFont(12, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft
        };

        var descriptionLabel = new Label
        {
            Text = description,
            Dock = DockStyle.Top,
            Height = 26,
            ForeColor = Color.FromArgb(112, 124, 143),
            Font = CreateFont(8.5f),
            TextAlign = ContentAlignment.MiddleLeft
        };

        chart.Dock = DockStyle.Fill;
        chart.BackColor = Color.White;

        card.Controls.Add(chart);
        card.Controls.Add(descriptionLabel);
        card.Controls.Add(titleLabel);

        return card;
    }

    private static Panel CreateBarChart(
        SalesItem[] items,
        Color accent)
    {
        var panel = new BufferedPanel();
        var maximum = Math.Max(1, items.Max(item => item.Value));

        panel.Paint += (_, e) =>
        {
            var graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            var rowHeight = Math.Max(
                48,
                panel.ClientSize.Height /
                    Math.Max(1, items.Length));

            const int labelWidth = 150;
            const int valueWidth = 72;
            const int top = 10;

            var availableWidth = Math.Max(
                40,
                panel.ClientSize.Width -
                    labelWidth -
                    valueWidth -
                    20);

            for (var i = 0; i < items.Length; i++)
            {
                var item = items[i];
                var y = top + i * rowHeight;
                var barWidth = Math.Max(
                    6,
                    (int)(availableWidth *
                        ((double)item.Value / maximum)));

                using var trackBrush = new SolidBrush(
                    Color.FromArgb(240, 243, 248));
                using var barBrush = new SolidBrush(accent);
                using var textBrush = new SolidBrush(
                    Color.FromArgb(72, 88, 112));
                using var font = CreateFont(9);

                graphics.DrawString(
                    item.Name,
                    font,
                    textBrush,
                    new RectangleF(
                        0,
                        y,
                        labelWidth - 10,
                        rowHeight),
                    new StringFormat
                    {
                        LineAlignment = StringAlignment.Center
                    });

                graphics.FillRectangle(
                    trackBrush,
                    labelWidth,
                    y + 12,
                    availableWidth,
                    22);

                graphics.FillRectangle(
                    barBrush,
                    labelWidth,
                    y + 12,
                    barWidth,
                    22);

                using var valueBrush = new SolidBrush(accent);

                graphics.DrawString(
                    item.Value.ToString("N0"),
                    font,
                    valueBrush,
                    new RectangleF(
                        labelWidth + availableWidth + 8,
                        y,
                        valueWidth,
                        rowHeight),
                    new StringFormat
                    {
                        Alignment = StringAlignment.Far,
                        LineAlignment = StringAlignment.Center
                    });
            }
        };

        return panel;
    }

    private static Panel CreateDonutChart(
        SalesItem[] items,
        Color accent)
    {
        var panel = new BufferedPanel();

        panel.Paint += (_, e) =>
        {
            var graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            var percentages = new[] { 62f, 24f, 14f };
            var colors = new[]
            {
                accent,
                Color.FromArgb(227, 154, 85),
                Color.FromArgb(214, 109, 124)
            };

            var labels = new[]
            {
                "已完成",
                "处理中",
                "待处理"
            };

            var diameter = Math.Min(
                Math.Max(100, panel.ClientSize.Width - 40),
                Math.Max(100, panel.ClientSize.Height - 120));

            var bounds = new Rectangle(
                (panel.ClientSize.Width - diameter) / 2,
                10,
                diameter,
                diameter);

            var startAngle = -90f;

            for (var i = 0; i < percentages.Length; i++)
            {
                var sweep = 360f * percentages[i] / 100f;

                using var brush = new SolidBrush(colors[i]);

                graphics.FillPie(
                    brush,
                    bounds,
                    startAngle,
                    sweep);

                startAngle += sweep;
            }

            var holeSize = (int)(diameter * 0.58);
            var hole = new Rectangle(
                bounds.Left +
                    (bounds.Width - holeSize) / 2,
                bounds.Top +
                    (bounds.Height - holeSize) / 2,
                holeSize,
                holeSize);

            graphics.FillEllipse(Brushes.White, hole);

            using var centerFont =
                CreateFont(15, FontStyle.Bold);
            using var centerBrush = new SolidBrush(
                Color.FromArgb(28, 45, 75));

            var centerFormat = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            var total = items.Sum(item => item.Value);
            graphics.DrawString(
                total.ToString("N0"),
                centerFont,
                centerBrush,
                hole,
                centerFormat);

            var legendTop = bounds.Bottom + 18;

            for (var i = 0; i < labels.Length; i++)
            {
                var x = 10 + i *
                    Math.Max(
                        90,
                        (panel.ClientSize.Width - 20) /
                            labels.Length);

                using var brush = new SolidBrush(colors[i]);
                using var textBrush = new SolidBrush(
                    Color.FromArgb(72, 88, 112));
                using var font = CreateFont(8.5f);

                graphics.FillEllipse(brush, x, legendTop, 10, 10);
                graphics.DrawString(
                    $"{labels[i]} {percentages[i]:0}%",
                    font,
                    textBrush,
                    x + 16,
                    legendTop - 3);
            }
        };

        return panel;
    }

    private static void DrawBorder(
        Graphics graphics,
        Rectangle rectangle)
    {
        using var pen = new Pen(
            Color.FromArgb(228, 233, 241));

        rectangle.Width -= 1;
        rectangle.Height -= 1;

        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        graphics.DrawRectangle(pen, rectangle);
    }

    private static Font CreateFont(
        float size,
        FontStyle style = FontStyle.Regular) =>
        new("Microsoft YaHei UI", size, style);

    private  class BufferedPanel : Panel
    {
        public BufferedPanel()
        {
            SetStyle(
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.ResizeRedraw,
                true);

            UpdateStyles();
        }
    }

    private  record SalesSummary(
        string Title,
        string Value,
        string Description,
        string AccentColor);

    private  record SalesGroup(
        string Title,
        string AccentColor,
        string Description,
        SalesItem[] Items);

    private  record SalesItem(
        string Name,
        int Value,
        string Description);

}