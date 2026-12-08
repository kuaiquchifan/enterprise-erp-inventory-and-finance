using System.Drawing.Drawing2D;

namespace myclient.Views.Modules;

/// <summary>
/// 库存管理汇总与业务模块页面。
/// 顶部展示库存整体状况，下方展示各业务模块图表。
/// </summary>
public class InventoryManagementPage : UserControl
{
    private readonly FlowLayoutPanel _navigationPanel;
    private readonly Panel _detailHost;
    private readonly Dictionary<string, Control> _detailPages = new();
    private Button? _selectedButton;

    private class BufferedPanel : Panel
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

    private static readonly InventorySummary[] Summaries =
    [
        new(
            "库存总货值",
            "￥8,286,500",
            "较上月增长 8.6%",
            "#5B9EEB"),

        new(
            "库存商品",
            "1,286 SKU",
            "覆盖 12 个仓库",
            "#4AB0A5"),

        new(
            "库存预警",
            "68 项",
            "其中 16 项库存不足",
            "#E39A55"),

        new(
            "待处理盘点",
            "23 单",
            "差异待确认 8 单",
            "#D66D7C")
    ];

    private static readonly InventoryGroup[] Groups =
    [
        new(
            "库存查询",
            "#5B9EEB",
            "实时库存、商品库存、仓库库存与库存历史查询",
            [
                new("实时库存查询", 42860, "42,860 件", "可用 35,268 件"),
                new("商品库存明细", 1286, "1,286 SKU", "在售 1,102 SKU"),
                new("仓库库存查询", 12, "12 个仓库", "正常仓库 11 个"),
                new("可用库存查询", 35268, "35,268 件", "占库存 82.3%"),
                new("库存历史查询", 8624, "8,624 条", "本月新增 1,286 条")
            ]),

        new(
            "出入库管理",
            "#4AB0A5",
            "其他入库、其他出库、生产入库与生产领料出库",
            [
                new("其他入库单", 126, "126 单", "待审核 18 单"),
                new("其他出库单", 86, "86 单", "已完成 72 单"),
                new("生产入库单", 238, "238 单", "今日入库 26 单"),
                new("生产领料出库", 312, "312 单", "待出库 16 单")
            ]),

        new(
            "仓库调拨",
            "#8B7EE8",
            "仓库之间的调拨申请、调拨执行及调拨记录",
            [
                new("调拨申请", 68, "68 单", "待审批 12 单"),
                new("调拨单管理", 52, "52 单", "执行中 8 单"),
                new("调拨记录", 486, "486 条", "本月新增 52 条")
            ]),

        new(
            "库存盘点",
            "#E39A55",
            "盘点任务、盘点单、盘点差异及历史盘点记录",
            [
                new("盘点任务", 36, "36 项", "进行中 9 项"),
                new("盘点单管理", 23, "23 单", "待确认 8 单"),
                new("盘点差异分析", 86, "86 项", "异常差异 16 项"),
                new("盘点记录", 268, "268 条", "本月盘点 23 次")
            ]),

        new(
            "库存调整",
            "#D66D7C",
            "库存数量、成本、冻结解冻及报损业务处理",
            [
                new("数量调整", 82, "82 单", "本月新增 26 单"),
                new("成本调整", 36, "36 单", "待审批 6 单"),
                new("库存冻结与解冻", 58, "58 单", "当前冻结 12 单"),
                new("报损处理", 21, "21 单", "待确认 5 单")
            ]),

        new(
            "库存预警",
            "#4F9CA8",
            "安全库存、库存不足、积压及临期商品预警",
            [
                new("安全库存预警", 26, "26 项", "紧急预警 4 项"),
                new("库存不足预警", 16, "16 项", "急需补货 7 项"),
                new("库存积压预警", 18, "18 项", "严重积压 3 项"),
                new("临期商品预警", 8, "8 项", "30 日内到期 5 项")
            ]),

        new(
            "批次与序列号",
            "#5AA66F",
            "商品批次、序列号、商品追溯及有效期管理",
            [
                new("批次管理", 386, "386 个批次", "异常批次 3 个"),
                new("序列号管理", 12680, "12,680 个", "在库 10,286 个"),
                new("商品追溯", 268, "268 条记录", "本月追溯 46 次"),
                new("有效期管理", 186, "186 项", "临近有效期 8 项")
            ])
    ];

    private static readonly Color[] ChartColors =
    [
        Color.FromArgb(91, 158, 235),
        Color.FromArgb(74, 176, 165),
        Color.FromArgb(139, 126, 232),
        Color.FromArgb(227, 154, 85),
        Color.FromArgb(214, 109, 124)
    ];

    public InventoryManagementPage()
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
            panel.ColumnStyles.Add(
                new ColumnStyle(
                    SizeType.Percent,
                    100f / Summaries.Length));

            panel.Controls.Add(
                CreateSummaryCard(Summaries[index]),
                index,
                0);
        }

        return panel;
    }

    private static Control CreateSummaryCard(InventorySummary item)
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
            Height = 30,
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

    private static Button CreateNavigationButton(InventoryGroup group)
    {
        var button = new Button
        {
            Text = group.Title,
            Width = 132,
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
        InventoryGroup group,
        Button? button = null)
    {
        button ??= _navigationPanel.Controls
            .OfType<Button>()
            .FirstOrDefault(item =>
                item.Tag is InventoryGroup inventoryGroup &&
                inventoryGroup.Title == group.Title);

        SetSelectedButton(button);

        _detailHost.SuspendLayout();

        try
        {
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

            foreach (Control page in _detailHost.Controls)
                page.Visible = ReferenceEquals(page, detailPage);

            detailPage.BringToFront();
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
            _selectedButton.ForeColor =
                Color.FromArgb(72, 88, 112);
            _selectedButton.FlatAppearance.BorderColor =
                Color.FromArgb(220, 227, 237);
        }

        if (button is null)
            return;

        var group = (InventoryGroup)button.Tag!;
        var accent = ColorTranslator.FromHtml(group.AccentColor);

        button.BackColor = accent;
        button.ForeColor = Color.White;
        button.FlatAppearance.BorderColor = accent;

        _selectedButton = button;
    }

    private static Control CreateGroupDetail(InventoryGroup group)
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

        root.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 66));
        root.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 34));

        // root.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
        // root.RowStyles.Add(new RowStyle(SizeType.Absolute, 132));
        // root.RowStyles.Add(new RowStyle(SizeType.Absolute, 340));

        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 88));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 170));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 340));

        var header = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Margin = new Padding(0, 0, 12, 10),
            Padding = new Padding(16, 8, 16, 8)
        };

        header.Paint += (_, e) =>
            DrawBorder(e.Graphics, header.ClientRectangle);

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

        root.Controls.Add(
            CreateChartCard(
                $"{group.Title}业务量对比",
                "当前各业务子项数据对比",
                CreateBarChart(group.Items, accent)),
            0,
            2);

        root.Controls.Add(
            CreateChartCard(
                $"{group.Title}数据占比",
                "各业务子项占比分布",
                CreateDonutChart(group.Items)),
            1,
            2);

        return root;
    }

    private static Control CreateItemCards(InventoryGroup group)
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

        for (var index = 0; index < group.Items.Length; index++)
        {
            panel.ColumnStyles.Add(
                new ColumnStyle(
                    SizeType.Percent,
                    100f / group.Items.Length));

            var item = group.Items[index];

            var card = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(0, 0, 12, 0),
                Padding = new Padding(12)
            };

            card.Paint += (_, e) =>
                DrawBorder(e.Graphics, card.ClientRectangle);

            card.Controls.Add(new Label
            {
                Text = item.Name,
                Dock = DockStyle.Top,
                Height = 42,
                ForeColor = Color.FromArgb(112, 124, 143),
                Font = CreateFont(9),
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = false
            });

            card.Controls.Add(new Label
            {
                Text = item.DisplayValue,
                Dock = DockStyle.Top,
                Height = 44,
                ForeColor = accent,
                Font = CreateFont(14, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            });

            card.Controls.Add(new Label
            {
                Text = item.Description,
                Dock = DockStyle.Fill,
                ForeColor = Color.FromArgb(72, 88, 112),
                Font = CreateFont(8.5f),
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            });

            panel.Controls.Add(card, index, 0);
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
            Padding = new Padding(16, 12, 16, 14)
        };

        card.Paint += (_, e) =>
            DrawBorder(e.Graphics, card.ClientRectangle);

        card.Controls.Add(chart);

        card.Controls.Add(new Label
        {
            Text = description,
            Dock = DockStyle.Top,
            Height = 28,
            ForeColor = Color.FromArgb(112, 124, 143),
            Font = CreateFont(9),
            TextAlign = ContentAlignment.MiddleLeft
        });

        card.Controls.Add(new Label
        {
            Text = title,
            Dock = DockStyle.Top,
            Height = 32,
            ForeColor = Color.FromArgb(28, 45, 75),
            Font = CreateFont(13, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft
        });

        chart.Dock = DockStyle.Fill;
        chart.BackColor = Color.White;

        return card;
    }

    private static Control CreateBarChart(
        IReadOnlyList<InventoryItem> items,
        Color accent)
    {
        var panel = new BufferedPanel();

        panel.Paint += (_, e) =>
        {
            if (items.Count == 0)
                return;

            var graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            const int left = 142;
            const int right = 70;
            const int top = 12;
            const int rowHeight = 48;

            var availableWidth = Math.Max(
                80,
                panel.ClientSize.Width - left - right);

            var maximum = Math.Max(
                1d,
                items.Max(item => item.ChartValue));

            using var textBrush =
                new SolidBrush(Color.FromArgb(72, 88, 112));
            using var valueBrush =
                new SolidBrush(accent);
            using var trackBrush =
                new SolidBrush(Color.FromArgb(238, 242, 247));
            using var barBrush =
                new SolidBrush(accent);
            using var nameFont = CreateFont(9);
            using var valueFont = CreateFont(
                9,
                FontStyle.Bold);

            var format = new StringFormat
            {
                LineAlignment = StringAlignment.Center,
                Alignment = StringAlignment.Near,
                Trimming = StringTrimming.EllipsisCharacter
            };

            for (var index = 0; index < items.Count; index++)
            {
                var item = items[index];
                var rowTop = top + index * rowHeight;

                graphics.DrawString(
                    item.Name,
                    nameFont,
                    textBrush,
                    new RectangleF(0, rowTop, left - 10, 30),
                    format);

                var track = new Rectangle(
                    left,
                    rowTop + 5,
                    availableWidth,
                    20);

                graphics.FillRectangle(trackBrush, track);

                var barWidth = Math.Max(
                    4,
                    (int)(availableWidth *
                          item.ChartValue /
                          maximum));

                using var barPath = CreateRoundedRectangle(
                    new Rectangle(
                        left,
                        rowTop + 5,
                        barWidth,
                        20),
                    5);

                graphics.FillPath(barBrush, barPath);

                graphics.DrawString(
                    item.ChartValue.ToString("N0"),
                    valueFont,
                    valueBrush,
                    left + availableWidth + 10,
                    rowTop + 2);
            }
        };

        return panel;
    }

    private static Control CreateDonutChart(
        IReadOnlyList<InventoryItem> items)
    {
        var panel = new BufferedPanel();

        panel.Paint += (_, e) =>
        {
            if (items.Count == 0)
                return;

            var graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            var chartSize = Math.Min(
                panel.ClientSize.Width - 140,
                panel.ClientSize.Height - 26);

            chartSize = Math.Max(100, chartSize);

            var chartBounds = new Rectangle(
                8,
                (panel.ClientSize.Height - chartSize) / 2,
                chartSize,
                chartSize);

            var centerBounds = new Rectangle(
                chartBounds.Left + chartSize / 4,
                chartBounds.Top + chartSize / 4,
                chartSize / 2,
                chartSize / 2);

            var total = Math.Max(
                1,
                items.Sum(item => item.ChartValue));

            var startAngle = -90f;

            for (var index = 0; index < items.Count; index++)
            {
                var sweepAngle =
                    (float)(items[index].ChartValue * 360d / total);

                using var brush = new SolidBrush(
                    ChartColors[index % ChartColors.Length]);

                graphics.FillPie(
                    brush,
                    chartBounds,
                    startAngle,
                    sweepAngle);

                startAngle += sweepAngle;
            }

            using var centerBrush =
                new SolidBrush(Color.White);

            graphics.FillEllipse(centerBrush, centerBounds);

            using var centerFont = CreateFont(
                11,
                FontStyle.Bold);
            using var centerValueBrush =
                new SolidBrush(Color.FromArgb(28, 45, 75));

            var valueFormat = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            graphics.DrawString(
                total.ToString("N0"),
                centerFont,
                centerValueBrush,
                centerBounds,
                valueFormat);

            var legendX = chartBounds.Right + 16;
            var legendY = Math.Max(
                8,
                (panel.ClientSize.Height -
                    items.Count * 34) / 2);

            using var legendFont = CreateFont(8.5f);
            using var legendBrush =
                new SolidBrush(Color.FromArgb(72, 88, 112));

            for (var index = 0; index < items.Count; index++)
            {
                var color =
                    ChartColors[index % ChartColors.Length];

                using var legendColor =
                    new SolidBrush(color);

                var itemY = legendY + index * 34;

                graphics.FillRectangle(
                    legendColor,
                    legendX,
                    itemY + 5,
                    10,
                    10);

                graphics.DrawString(
                    items[index].Name,
                    legendFont,
                    legendBrush,
                    legendX + 16,
                    itemY);
            }
        };

        return panel;
    }

    private static GraphicsPath CreateRoundedRectangle(
        Rectangle bounds,
        int radius)
    {
        var path = new GraphicsPath();
        var diameter = radius * 2;

        path.AddArc(
            bounds.X,
            bounds.Y,
            diameter,
            diameter,
            180,
            90);

        path.AddArc(
            bounds.Right - diameter,
            bounds.Y,
            diameter,
            diameter,
            270,
            90);

        path.AddArc(
            bounds.Right - diameter,
            bounds.Bottom - diameter,
            diameter,
            diameter,
            0,
            90);

        path.AddArc(
            bounds.X,
            bounds.Bottom - diameter,
            diameter,
            diameter,
            90,
            90);

        path.CloseFigure();
        return path;
    }

    private static void DrawBorder(
        Graphics graphics,
        Rectangle rectangle)
    {
        using var pen = new Pen(
            Color.FromArgb(226, 232, 241));

        graphics.DrawRectangle(
            pen,
            rectangle.X,
            rectangle.Y,
            rectangle.Width - 1,
            rectangle.Height - 1);
    }

    private static Font CreateFont(
        float size,
        FontStyle style = FontStyle.Regular) =>
        new("Microsoft YaHei UI", size, style);

    private record InventorySummary(
        string Title,
        string Value,
        string Description,
        string AccentColor);

    private record InventoryGroup(
        string Title,
        string AccentColor,
        string Description,
        InventoryItem[] Items);

    private record InventoryItem(
        string Name,
        long ChartValue,
        string DisplayValue,
        string Description);
}