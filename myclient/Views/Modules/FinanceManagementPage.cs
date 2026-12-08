using System.Drawing.Drawing2D;

namespace myclient.Views.Modules;

/// <summary>
/// 财务管理汇总与业务模块页面。
/// </summary>
public class FinanceManagementPage : UserControl
{
    private readonly FlowLayoutPanel _navigationPanel;
    private readonly Panel _detailHost;
    private readonly Dictionary<string, Control> _detailPages = new();
    private Button? _selectedButton;

    private static readonly FinanceSummary[] Summaries =
    [
        new("应收账款", "￥3,286,500", "本月预计回款 ￥826,000", "#5B9EEB"),
        new("应付账款", "￥1,685,200", "本月待付款 ￥428,000", "#D66D7C"),
        new("账户余额", "￥5,628,900", "现金及银行账户合计", "#4AB0A5"),
        new("本月利润", "￥862,360", "较上月增长 9.6%", "#8B7EE8")
    ];

    private static readonly FinanceGroup[] Groups =
    [
        new(
            "应收账款",
            "#5B9EEB",
            "客户应收款、账龄分析及收款核销管理",
            [
                new("客户应收账款", 3286500, "￥3,286,500", "客户 186 家"),
                new("应收账款明细", 1268, "1,268 条", "待确认 36 条"),
                new("应收账款账龄", 685200, "￥685,200", "逾期占比 20.8%"),
                new("收款核销", 826000, "￥826,000", "本月已核销")
            ]),

        new(
            "应付账款",
            "#D66D7C",
            "供应商应付款、账龄分析及付款核销管理",
            [
                new("供应商应付账款", 1685200, "￥1,685,200", "供应商 86 家"),
                new("应付账款明细", 968, "968 条", "待确认 28 条"),
                new("应付账款账龄", 428000, "￥428,000", "逾期占比 25.4%"),
                new("付款核销", 368000, "￥368,000", "本月已核销")
            ]),

        new(
            "资金管理",
            "#4AB0A5",
            "现金、银行账户、收支明细及银行对账管理",
            [
                new("现金账户", 286000, "￥286,000", "账户 8 个"),
                new("银行账户", 5342900, "￥5,342,900", "账户 12 个"),
                new("收支明细", 2686, "2,686 条", "本月新增 386 条"),
                new("银行对账", 26, "26 户", "已匹配 22 户"),
                new("资金转账", 68, "68 笔", "待确认 6 笔")
            ]),

        new(
            "会计凭证",
            "#8B7EE8",
            "凭证录入、审核、记账及查询管理",
            [
                new("凭证录入", 1286, "1,286 张", "本月新增"),
                new("凭证审核", 86, "86 张", "待审核"),
                new("凭证记账", 1200, "1,200 张", "完成率 93.3%"),
                new("凭证查询", 18680, "18,680 张", "累计凭证")
            ]),

        new(
            "总账管理",
            "#E39A55",
            "会计科目、总账、明细账及月末结账管理",
            [
                new("会计科目", 168, "168 个", "启用 156 个"),
                new("总账", 18680, "18,680 条", "本年累计"),
                new("明细账", 28600, "28,600 条", "本年累计"),
                new("科目余额表", 168, "168 个科目", "已生成"),
                new("试算平衡表", 1, "已平衡", "差额 ￥0"),
                new("月末结账", 11, "11 期", "本月待结账")
            ]),

        new(
            "发票管理",
            "#4F9CA8",
            "销售发票、采购发票登记及发票查询",
            [
                new("销项发票", 386, "386 张", "未认证 18 张"),
                new("进项发票", 268, "268 张", "待认证 26 张"),
                new("发票登记", 654, "654 张", "本月累计"),
                new("发票查询", 8620, "8,620 张", "历史发票")
            ]),

        new(
            "费用管理",
            "#5AA66F",
            "日常费用、费用报销、审批及部门统计",
            [
                new("日常费用", 286500, "￥286,500", "本月累计"),
                new("费用报销", 386, "386 单", "待审批 32 单"),
                new("报销审批", 354, "354 单", "通过率 91.7%"),
                new("部门费用统计", 12, "12 个部门", "已完成统计")
            ]),

        new(
            "成本核算",
            "#667FEA",
            "商品成本、销售成本、库存成本及毛利核算",
            [
                new("商品成本", 2686000, "￥2,686,000", "商品 1,286 个"),
                new("销售成本", 1865000, "￥1,865,000", "本月销售成本"),
                new("库存成本", 8286500, "￥8,286,500", "当前库存"),
                new("商品毛利", 862360, "￥862,360", "毛利率 31.6%")
            ])
    ];

    private static readonly Color[] ChartColors =
    [
        Color.FromArgb(91, 158, 235),
        Color.FromArgb(74, 176, 165),
        Color.FromArgb(139, 126, 232),
        Color.FromArgb(227, 154, 85),
        Color.FromArgb(214, 109, 124),
        Color.FromArgb(102, 127, 234)
    ];

    public FinanceManagementPage()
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

        // 顶部整体卡片
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 172));

        // 财务子模块导航
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 112));

        // 子项详情图表
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        root.Controls.Add(CreateSummaryPanel(), 0, 0);

        _navigationPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoScroll = false,
            WrapContents = true,
            FlowDirection = FlowDirection.LeftToRight,
            BackColor = Color.Transparent,
            Margin = new Padding(0),
            Padding = new Padding(0, 4, 0, 10)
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
            Margin = new Padding(0),
            Padding = new Padding(0),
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

            panel.Controls.Add(CreateSummaryCard(Summaries[index]), index, 0);
        }

        return panel;
    }

    private static Control CreateSummaryCard(FinanceSummary item)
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

        var title = new Label
        {
            Text = item.Title,
            Dock = DockStyle.Top,
            Height = 30,
            ForeColor = Color.FromArgb(112, 124, 143),
            Font = CreateFont(10),
            TextAlign = ContentAlignment.MiddleLeft
        };

        var value = new Label
        {
            Text = item.Value,
            Dock = DockStyle.Top,
            Height = 52,
            ForeColor = Color.FromArgb(28, 45, 75),
            Font = CreateFont(18, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft
        };

        var description = new Label
        {
            Text = item.Description,
            Dock = DockStyle.Fill,
            ForeColor = accent,
            Font = CreateFont(9),
            TextAlign = ContentAlignment.MiddleLeft
        };

        body.Controls.Add(description);
        body.Controls.Add(value);
        body.Controls.Add(title);

        card.Controls.Add(body);
        card.Controls.Add(accentBar);

        return card;
    }

    private static Button CreateNavigationButton(FinanceGroup group)
    {
        var button = new Button
        {
            Text = group.Title,
            Width = 132,
            Height = 42,
            FlatStyle = FlatStyle.Flat,
            Margin = new Padding(0, 0, 10, 10),
            BackColor = Color.White,
            ForeColor = Color.FromArgb(72, 88, 112),
            Font = CreateFont(10, FontStyle.Bold),
            Tag = group,
            Cursor = Cursors.Hand
        };

        button.FlatAppearance.BorderColor = Color.FromArgb(220, 227, 237);
        button.FlatAppearance.BorderSize = 1;

        return button;
    }

    private void ShowGroup(FinanceGroup group, Button? button = null)
    {
        button ??= _navigationPanel.Controls
            .OfType<Button>()
            .FirstOrDefault(item =>
                item.Tag is FinanceGroup value &&
                value.Title == group.Title);

        SetSelectedButton(button);

        _detailHost.SuspendLayout();

        try
        {
            if (!_detailPages.TryGetValue(group.Title, out var page))
            {
                page = CreateGroupDetail(group);
                page.Dock = DockStyle.Fill;
                page.Visible = false;

                _detailHost.Controls.Add(page);
                _detailPages.Add(group.Title, page);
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

    private void SetSelectedButton(Button? button)
    {
        if (_selectedButton is not null)
        {
            _selectedButton.BackColor = Color.White;
            _selectedButton.ForeColor = Color.FromArgb(72, 88, 112);
            _selectedButton.FlatAppearance.BorderColor =
                Color.FromArgb(220, 227, 237);
        }

        if (button is null)
            return;

        var group = (FinanceGroup)button.Tag!;
        var accent = ColorTranslator.FromHtml(group.AccentColor);

        button.BackColor = accent;
        button.ForeColor = Color.White;
        button.FlatAppearance.BorderColor = accent;

        _selectedButton = button;
    }

    private static Control CreateGroupDetail(FinanceGroup group)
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

        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36));

        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 84));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 162));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 340));

        var header = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Margin = new Padding(0, 0, 12, 10),
            Padding = new Padding(16, 12, 16, 8)
        };

        header.Paint += (_, e) =>
            DrawBorder(e.Graphics, header.ClientRectangle);

        var title = new Label
        {
            Text = group.Title,
            Dock = DockStyle.Top,
            Height = 32,
            ForeColor = Color.FromArgb(28, 45, 75),
            Font = CreateFont(14, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft
        };

        header.Controls.Add(title);

        root.Controls.Add(header, 0, 0);
        root.SetColumnSpan(header, 2);

        var items = CreateItemCards(group);
        root.Controls.Add(items, 0, 1);
        root.SetColumnSpan(items, 2);

        root.Controls.Add(
            CreateChartCard(
                $"{group.Title}业务指标",
                "当前模块各子项数据对比",
                CreateBarChart(group.Items, accent)),
            0,
            2);

        root.Controls.Add(
            CreateChartCard(
                $"{group.Title}数据占比",
                "各业务子项数据分布",
                CreateDonutChart(group.Items)),
            1,
            2);

        return root;
    }

    private static Control CreateItemCards(FinanceGroup group)
    {
        var accent = ColorTranslator.FromHtml(group.AccentColor);

        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = group.Items.Length,
            RowCount = 1,
            Margin = new Padding(0),
            Padding = new Padding(0, 0, 0, 10)
        };

        foreach (var item in group.Items)
        {
            panel.ColumnStyles.Add(new ColumnStyle(
                SizeType.Percent,
                100f / group.Items.Length));

            var card = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(0, 0, 12, 0),
                Padding = new Padding(12)
            };

            card.Paint += (_, e) =>
                DrawBorder(e.Graphics, card.ClientRectangle);

            var name = new Label
            {
                Text = item.Name,
                Dock = DockStyle.Top,
                Height = 34,
                ForeColor = Color.FromArgb(72, 88, 112),
                Font = CreateFont(9, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };

            var value = new Label
            {
                Text = item.DisplayValue,
                Dock = DockStyle.Top,
                Height = 46,
                ForeColor = Color.FromArgb(28, 45, 75),
                Font = CreateFont(14, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };

            var detail = new Label
            {
                Text = item.Description,
                Dock = DockStyle.Fill,
                ForeColor = accent,
                Font = CreateFont(8.5f),
                TextAlign = ContentAlignment.MiddleLeft
            };

            card.Controls.Add(detail);
            card.Controls.Add(value);
            card.Controls.Add(name);

            panel.Controls.Add(card);
        }

        return panel;
    }

    private static Panel CreateChartCard(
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
            Height = 32,
            ForeColor = Color.FromArgb(28, 45, 75),
            Font = CreateFont(12, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft
        };

        var descriptionLabel = new Label
        {
            Text = description,
            Dock = DockStyle.Top,
            Height = 28,
            ForeColor = Color.FromArgb(112, 124, 143),
            Font = CreateFont(9),
            TextAlign = ContentAlignment.MiddleLeft
        };

        chart.Dock = DockStyle.Fill;
        chart.BackColor = Color.White;

        card.Controls.Add(chart);
        card.Controls.Add(descriptionLabel);
        card.Controls.Add(titleLabel);

        return card;
    }

    private static Control CreateBarChart(
        FinanceItem[] items,
        Color accent)
    {
        var chart = new BufferedPanel();

        chart.Paint += (_, e) =>
        {
            var graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            if (items.Length == 0)
                return;

            var rect = chart.ClientRectangle;
            const int labelWidth = 120;
            const int valueWidth = 100;
            const int top = 18;
            const int rowHeight = 46;

            var maximum = Math.Max(1m, items.Max(item => item.Value));
            var barAreaWidth = Math.Max(
                40,
                rect.Width - labelWidth - valueWidth - 30);

            for (var index = 0; index < items.Length; index++)
            {
                var item = items[index];
                var y = top + index * rowHeight;

                if (y + 32 > rect.Bottom)
                    break;

                using var labelBrush = new SolidBrush(
                    Color.FromArgb(72, 88, 112));

                using var valueBrush = new SolidBrush(accent);
                using var trackBrush = new SolidBrush(
                    Color.FromArgb(238, 242, 247));
                using var barBrush = new SolidBrush(
                    Color.FromArgb(
                        220,
                        accent.R,
                        accent.G,
                        accent.B));
                using var font = CreateFont(9);

                graphics.DrawString(
                    item.Name,
                    font,
                    labelBrush,
                    0,
                    y + 5);

                var track = new Rectangle(
                    labelWidth,
                    y + 7,
                    barAreaWidth,
                    20);

                graphics.FillRectangle(trackBrush, track);

                var width = Math.Max(
                    5,
                    (int)(barAreaWidth * (item.Value / maximum)));

                graphics.FillRectangle(
                    barBrush,
                    track.X,
                    track.Y,
                    width,
                    track.Height);

                graphics.DrawString(
                    item.DisplayValue,
                    font,
                    valueBrush,
                    track.Right + 10,
                    y + 5);
            }
        };

        return chart;
    }

    private static Control CreateDonutChart(FinanceItem[] items)
    {
        var chart = new BufferedPanel();

        chart.Paint += (_, e) =>
        {
            var graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            if (items.Length == 0)
                return;

            var total = items.Sum(item => item.Value);

            if (total <= 0)
                return;

            var size = Math.Max(
                80,
                Math.Min(
                    chart.ClientSize.Height - 110,
                    chart.ClientSize.Width - 30));

            var bounds = new Rectangle(
                (chart.ClientSize.Width - size) / 2,
                8,
                size,
                size);

            var startAngle = -90f;

            for (var index = 0; index < items.Length; index++)
            {
                var sweepAngle =
                    (float)(items[index].Value / total * 360);

                using var brush = new SolidBrush(
                    ChartColors[index % ChartColors.Length]);

                graphics.FillPie(
                    brush,
                    bounds,
                    startAngle,
                    sweepAngle);

                startAngle += sweepAngle;
            }

            var innerSize = (int)(size * 0.58);

            var innerBounds = new Rectangle(
                bounds.Left + (bounds.Width - innerSize) / 2,
                bounds.Top + (bounds.Height - innerSize) / 2,
                innerSize,
                innerSize);

            using (var holeBrush = new SolidBrush(Color.White))
                graphics.FillEllipse(holeBrush, innerBounds);

            using var totalFont = CreateFont(13, FontStyle.Bold);
            using var textBrush = new SolidBrush(
                Color.FromArgb(28, 45, 75));

            var totalText = "整体";
            var textSize = graphics.MeasureString(totalText, totalFont);

            graphics.DrawString(
                totalText,
                totalFont,
                textBrush,
                innerBounds.Left +
                    (innerBounds.Width - textSize.Width) / 2,
                innerBounds.Top +
                    (innerBounds.Height - textSize.Height) / 2);

            var legendY = bounds.Bottom + 12;

            for (var index = 0; index < items.Length; index++)
            {
                if (legendY + 22 > chart.ClientSize.Height)
                    break;

                var color = ChartColors[index % ChartColors.Length];

                using var legendBrush = new SolidBrush(color);
                using var font = CreateFont(8.5f);
                using var labelBrush = new SolidBrush(
                    Color.FromArgb(72, 88, 112));

                graphics.FillRectangle(
                    legendBrush,
                    10,
                    legendY + 4,
                    10,
                    10);

                graphics.DrawString(
                    items[index].Name,
                    font,
                    labelBrush,
                    26,
                    legendY);

                legendY += 23;
            }
        };

        return chart;
    }

    private static void DrawBorder(Graphics graphics, Rectangle bounds)
    {
        using var pen = new Pen(Color.FromArgb(224, 230, 239));

        bounds.Width = Math.Max(0, bounds.Width - 1);
        bounds.Height = Math.Max(0, bounds.Height - 1);

        graphics.DrawRectangle(pen, bounds);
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
            BackColor = Color.White;
        }
    }

    private record FinanceSummary(
        string Title,
        string Value,
        string Description,
        string AccentColor);

    private record FinanceItem(
        string Name,
        decimal Value,
        string DisplayValue,
        string Description);

    private record FinanceGroup(
        string Title,
        string AccentColor,
        string Description,
        FinanceItem[] Items);
}