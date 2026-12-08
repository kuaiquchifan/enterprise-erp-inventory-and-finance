using System.Drawing.Drawing2D;
using System.Globalization;

namespace myclient.Views.Modules;

/// <summary>
/// 采购管理汇总仪表盘。
/// </summary>
public class PurchaseManagementPage : UserControl
{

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
    private static Panel CreateChartPanel()
    {
        return new BufferedPanel
        {
            BackColor = Color.White
        };
    }
    private static readonly PurchaseSummaryItem[] Summaries =
    [
        new(
            "本月采购金额",
            "￥2,486,500",
            "较上月增长 12.8%",
            "#5B9EEB",
            "采购总额"),

        new(
            "采购订单",
            "186 单",
            "本月新增 42 单",
            "#4AB0A5",
            "订单总量"),

        new(
            "待入库",
            "32 单",
            "其中 6 单即将逾期",
            "#E39A55",
            "待处理"),

        new(
            "应付账款",
            "￥685,200",
            "本月待付 ￥218,000",
            "#D66D7C",
            "供应商结算")
    ];

    private static readonly PurchaseChartItem[] MonthlyTrend =
    [
        new("1月", 82),
        new("2月", 96),
        new("3月", 91),
        new("4月", 128),
        new("5月", 142),
        new("6月", 158),
        new("7月", 151),
        new("8月", 176),
        new("9月", 168),
        new("10月", 192),
        new("11月", 210),
        new("12月", 248)
    ];

    private static readonly PurchaseChartItem[] CategoryData =
    [
        new("原材料", 1086500),
        new("办公用品", 286500),
        new("生产设备", 624000),
        new("包装材料", 289500),
        new("其他", 200000)
    ];

    private static readonly PurchaseChartItem[] SupplierData =
    [
        new("恒达材料有限公司", 568000),
        new("远航设备制造", 426000),
        new("华泰包装集团", 368000),
        new("联创办公用品", 285000),
        new("盛达化工供应", 238000)
    ];

    private static readonly PurchaseChartItem[] OrderStatusData =
    [
        new("已完成", 112),
        new("待入库", 32),
        new("审批中", 24),
        new("已退回", 8),
        new("已取消", 10)
    ];

    public PurchaseManagementPage()
    {
        SetStyle(
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.UserPaint,
            true);

        UpdateStyles();

        Dock = DockStyle.Fill;
        BackColor = Color.FromArgb(244, 247, 252);
        Padding = new Padding(0);

        SuspendLayout();

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.FromArgb(244, 247, 252),
            Margin = new Padding(0),
            Padding = new Padding(0)
        };

        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 190));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var summaryPanel = CreateSummaryPanel();

        var chartPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 2,
            AutoScroll = true,
            BackColor = Color.FromArgb(244, 247, 252),
            Margin = new Padding(0),
            Padding = new Padding(0, 0, 0, 16)
        };

        chartPanel.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 50));
        chartPanel.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 50));

        chartPanel.RowStyles.Add(
            new RowStyle(SizeType.Absolute, 320));
        chartPanel.RowStyles.Add(
            new RowStyle(SizeType.Absolute, 320));

        chartPanel.Controls.Add(
            CreateChartCard(
                "采购金额趋势",
                "最近 12 个月采购金额走势，单位：万元",
                CreateLineChart(MonthlyTrend)),
            0,
            0);

        chartPanel.Controls.Add(
            CreateChartCard(
                "采购分类占比",
                "按采购类别统计本月采购金额",
                CreateDonutChart(CategoryData)),
            1,
            0);

        chartPanel.Controls.Add(
            CreateChartCard(
                "供应商采购排名",
                "本月采购金额排名前五供应商",
                CreateHorizontalBarChart(
                    SupplierData,
                    Color.FromArgb(75, 143, 224))),
            0,
            1);

        chartPanel.Controls.Add(
            CreateChartCard(
                "采购订单状态",
                "本月采购订单处理状态分布",
                CreateStatusChart(OrderStatusData)),
            1,
            1);

        root.Controls.Add(summaryPanel, 0, 0);
        root.Controls.Add(chartPanel, 0, 1);

        Controls.Add(root);

        ResumeLayout(false);
    }

    /// <summary>
    /// 创建顶部整体状况卡片。
    /// </summary>
    private static TableLayoutPanel CreateSummaryPanel()
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = Summaries.Length,
            RowCount = 1,
            BackColor = Color.FromArgb(244, 247, 252),
            Padding = new Padding(0, 0, 0, 12),
            Margin = new Padding(0)
        };

        foreach (var _ in Summaries)
        {
            panel.ColumnStyles.Add(
                new ColumnStyle(
                    SizeType.Percent,
                    100f / Summaries.Length));
        }

        for (var index = 0; index < Summaries.Length; index++)
        {
            panel.Controls.Add(
                CreateSummaryCard(Summaries[index]),
                index,
                0);
        }

        return panel;
    }

    private static Panel CreateSummaryCard(
        PurchaseSummaryItem item)
    {
        var accentColor = ColorTranslator.FromHtml(item.AccentColor);

        var card = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Margin = new Padding(0, 0, 12, 0),
            Padding = new Padding(18, 14, 14, 12)
        };

        card.Paint += (_, e) => DrawCardBorder(e.Graphics, card);

        var accent = new Panel
        {
            Dock = DockStyle.Left,
            Width = 5,
            BackColor = accentColor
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
            Height = 54,
            ForeColor = Color.FromArgb(28, 45, 75),
            Font = CreateFont(17, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft
        };

        var trend = new Label
        {
            Text = item.Description,
            Dock = DockStyle.Top,
            Height = 30,
            ForeColor = accentColor,
            Font = CreateFont(9),
            TextAlign = ContentAlignment.MiddleLeft
        };

        var tag = new Label
        {
            Text = item.Tag,
            AutoSize = true,
            Anchor = AnchorStyles.Bottom | AnchorStyles.Left,
            ForeColor = Color.FromArgb(132, 145, 165),
            BackColor = Color.FromArgb(244, 247, 252),
            Font = CreateFont(8.5f),
            Padding = new Padding(6, 3, 6, 3)
        };

        var body = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(10, 0, 0, 0)
        };

        body.Controls.Add(tag);
        body.Controls.Add(trend);
        body.Controls.Add(value);
        body.Controls.Add(title);

        card.Controls.Add(body);
        card.Controls.Add(accent);

        body.Layout += (_, _) =>
        {
            tag.Left = 14;
            tag.Top = Math.Max(
                0,
                body.ClientSize.Height - tag.Height);
        };

        return card;
    }

    /// <summary>
    /// 图表卡片。
    /// </summary>
    private static Panel CreateChartCard(
        string title,
        string description,
        Control chart)
    {
        var card = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Margin = new Padding(0, 0, 16, 16),
            // Padding = new Padding(18, 14, 18, 16)
            Padding = new Padding(12, 14, 10, 12)
        };

        card.Paint += (_, e) => DrawCardBorder(e.Graphics, card);

        var titleLabel = new Label
        {
            Text = title,
            Dock = DockStyle.Top,
            Height = 34,
            ForeColor = Color.FromArgb(28, 45, 75),
            Font = CreateFont(13, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft
        };

        var descriptionLabel = new Label
        {
            Text = description,
            Dock = DockStyle.Top,
            Height = 26,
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

    /// <summary>
    /// 折线趋势图。
    /// </summary>
    private static Panel CreateLineChart(
        IReadOnlyList<PurchaseChartItem> items)
    {
        // var panel = new Panel();
        var panel = CreateChartPanel();

        panel.Paint += (_, e) =>
        {
            var graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            const int left = 48;
            const int top = 18;
            const int right = 14;
            const int bottom = 34;

            var width = panel.ClientSize.Width - left - right;
            var height = panel.ClientSize.Height - top - bottom;

            if (width <= 0 || height <= 0 || items.Count == 0)
                return;

            var max = Math.Max(1, items.Max(item => item.Value));

            DrawChartGrid(graphics, left, top, width, height, max);

            var points = new PointF[items.Count];

            for (var index = 0; index < items.Count; index++)
            {
                var x = left
                    + width * index /
                    Math.Max(1, items.Count - 1);

                var y = top
                    + height
                    - (float)(items[index].Value / max) * height;

                points[index] = new PointF(x, y);
            }

            if (points.Length > 1)
            {
                var areaPath = new GraphicsPath();

                areaPath.AddLines(points);
                areaPath.AddLine(
                    points[^1],
                    new PointF(points[^1].X, top + height));
                areaPath.AddLine(
                    new PointF(points[0].X, top + height),
                    points[0]);

                areaPath.CloseFigure();

                var areaRectangle = areaPath.GetBounds();

                using var gradientBrush = new LinearGradientBrush(
                    areaRectangle,
                    Color.FromArgb(90, 91, 158, 235),
                    Color.FromArgb(8, 91, 158, 235),
                    LinearGradientMode.Vertical);

                graphics.FillPath(gradientBrush, areaPath);

                using var linePen = new Pen(
                    Color.FromArgb(73, 137, 219),
                    3);

                graphics.DrawLines(linePen, points);
            }

            using var pointBrush = new SolidBrush(
                Color.FromArgb(73, 137, 219));

            using var pointBorder = new Pen(Color.White, 2);
            using var labelFont = CreateFont(8);
            using var labelBrush = new SolidBrush(
                Color.FromArgb(112, 124, 143));

            foreach (var point in points)
            {
                graphics.FillEllipse(
                    pointBrush,
                    point.X - 4,
                    point.Y - 4,
                    8,
                    8);

                graphics.DrawEllipse(
                    pointBorder,
                    point.X - 4,
                    point.Y - 4,
                    8,
                    8);
            }

            for (var index = 0; index < items.Count; index++)
            {
                var point = points[index];

                var text = items[index].Name;
                var textSize = graphics.MeasureString(text, labelFont);

                graphics.DrawString(
                    text,
                    labelFont,
                    labelBrush,
                    point.X - textSize.Width / 2,
                    top + height + 8);
            }
        };

        return panel;
    }

    /// <summary>
    /// 环形采购分类图。
    /// </summary>
    private static Panel CreateDonutChart(
        IReadOnlyList<PurchaseChartItem> items)
    {
        // var panel = new Panel();
        var panel = CreateChartPanel();

        panel.Paint += (_, e) =>
        {
            var graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            var colors = new[]
            {
                Color.FromArgb(91, 158, 235),
                Color.FromArgb(74, 176, 165),
                Color.FromArgb(139, 126, 232),
                Color.FromArgb(227, 154, 85),
                Color.FromArgb(214, 109, 124)
            };

            var total = Math.Max(
                1d,
                items.Sum(item => item.Value));

            var chartSize = Math.Min(
                panel.ClientSize.Height - 18,
                panel.ClientSize.Width * 0.48f);

            var chartLeft = 10f;
            var chartTop =
                (panel.ClientSize.Height - chartSize) / 2f;

            var bounds = new RectangleF(
                chartLeft,
                chartTop,
                chartSize,
                chartSize);

            var startAngle = -90f;

            for (var index = 0; index < items.Count; index++)
            {
                var sweepAngle =
                    (float)(items[index].Value / total * 360);

                using var brush = new SolidBrush(
                    colors[index % colors.Length]);

                graphics.FillPie(
                    brush,
                    bounds,
                    startAngle,
                    sweepAngle);

                startAngle += sweepAngle;
            }

            var innerSize = chartSize * 0.57f;

            var innerBounds = new RectangleF(
                chartLeft + (chartSize - innerSize) / 2,
                chartTop + (chartSize - innerSize) / 2,
                innerSize,
                innerSize);

            graphics.FillEllipse(Brushes.White, innerBounds);

            var center = new PointF(
                bounds.Left + bounds.Width / 2,
                bounds.Top + bounds.Height / 2);

            using var totalFont = CreateFont(
                15,
                FontStyle.Bold);

            using var totalBrush = new SolidBrush(
                Color.FromArgb(28, 45, 75));

            using var captionFont = CreateFont(8.5f);
            using var captionBrush = new SolidBrush(
                Color.FromArgb(112, 124, 143));

            DrawCenteredText(
                graphics,
                "采购总额",
                captionFont,
                captionBrush,
                center.X,
                center.Y - 15);

            DrawCenteredText(
                graphics,
                "248.7万",
                totalFont,
                totalBrush,
                center.X,
                center.Y + 10);

            var legendLeft = chartLeft + chartSize + 24;
            var legendTop = Math.Max(
                12,
                (panel.ClientSize.Height -
                    items.Count * 34) / 2);

            using var legendFont = CreateFont(9);
            using var legendBrush = new SolidBrush(
                Color.FromArgb(45, 60, 82));

            for (var index = 0; index < items.Count; index++)
            {
                var y = legendTop + index * 34;
                var percent =
                    items[index].Value / total * 100;

                using var legendColor = new SolidBrush(
                    colors[index % colors.Length]);

                graphics.FillRectangle(
                    legendColor,
                    legendLeft,
                    y + 3,
                    11,
                    11);

                graphics.DrawString(
                    items[index].Name,
                    legendFont,
                    legendBrush,
                    legendLeft + 18,
                    y);

                var percentText =
                    $"{percent.ToString("0.0", CultureInfo.InvariantCulture)}%";

                var percentSize =
                    graphics.MeasureString(
                        percentText,
                        legendFont);

                graphics.DrawString(
                    percentText,
                    legendFont,
                    legendBrush,
                    Math.Max(
                        legendLeft + 100,
                        panel.ClientSize.Width -
                        percentSize.Width - 4),
                    y);
            }
        };

        return panel;
    }

    /// <summary>
    /// 横向柱状图。
    /// </summary>
    private static Panel CreateHorizontalBarChart(
        IReadOnlyList<PurchaseChartItem> items,
        Color accentColor)
    {
        // var panel = new Panel();
        var panel = CreateChartPanel();

        panel.Paint += (_, e) =>
        {
            var graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            var maximum = Math.Max(
                1d,
                items.Max(item => item.Value));

            const int labelWidth = 122;
            const int valueWidth = 78;
            const int rowHeight = 40;
            const int barHeight = 15;

            using var labelFont = CreateFont(9);
            using var valueFont = CreateFont(
                9,
                FontStyle.Bold);

            using var labelBrush = new SolidBrush(
                Color.FromArgb(72, 88, 112));

            using var valueBrush = new SolidBrush(
                accentColor);

            for (var index = 0; index < items.Count; index++)
            {
                var item = items[index];
                var y = index * rowHeight + 5;

                graphics.DrawString(
                    item.Name,
                    labelFont,
                    labelBrush,
                    0,
                    y + 1);

                var trackWidth = Math.Max(
                    60,
                    panel.ClientSize.Width -
                    labelWidth -
                    valueWidth);

                var trackBounds = new Rectangle(
                    labelWidth,
                    y + 2,
                    trackWidth,
                    barHeight);

                using var trackBrush = new SolidBrush(
                    Color.FromArgb(238, 242, 247));

                graphics.FillRectangle(
                    trackBrush,
                    trackBounds);

                var barWidth = Math.Max(
                    5,
                    (int)(trackWidth *
                        (item.Value / maximum)));

                using var barBrush = new SolidBrush(
                    accentColor);

                graphics.FillRectangle(
                    barBrush,
                    trackBounds.X,
                    trackBounds.Y,
                    barWidth,
                    barHeight);

                graphics.DrawString(
                    FormatMoney(item.Value),
                    valueFont,
                    valueBrush,
                    trackBounds.Right + 8,
                    y);
            }
        };

        return panel;
    }

    /// <summary>
    /// 订单状态图。
    /// </summary>
    private static Panel CreateStatusChart(
        IReadOnlyList<PurchaseChartItem> items)
    {
        // var panel = new Panel();
        var panel = CreateChartPanel();

        panel.Paint += (_, e) =>
        {
            var graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            var colors = new[]
            {
                Color.FromArgb(74, 176, 165),
                Color.FromArgb(91, 158, 235),
                Color.FromArgb(227, 154, 85),
                Color.FromArgb(214, 109, 124),
                Color.FromArgb(145, 152, 165)
            };

            var maximum = Math.Max(
                1d,
                items.Max(item => item.Value));

            const int labelWidth = 72;
            const int valueWidth = 54;
            const int rowHeight = 42;
            const int barHeight = 18;

            using var labelFont = CreateFont(9);
            using var valueFont = CreateFont(
                9,
                FontStyle.Bold);

            for (var index = 0; index < items.Count; index++)
            {
                var item = items[index];
                var y = index * rowHeight + 4;
                var accent = colors[index % colors.Length];

                using var textBrush = new SolidBrush(
                    Color.FromArgb(72, 88, 112));

                graphics.DrawString(
                    item.Name,
                    labelFont,
                    textBrush,
                    0,
                    y + 3);

                var trackWidth = Math.Max(
                    50,
                    panel.ClientSize.Width -
                    labelWidth -
                    valueWidth);

                using var trackBrush = new SolidBrush(
                    Color.FromArgb(239, 243, 248));

                graphics.FillRectangle(
                    trackBrush,
                    labelWidth,
                    y + 2,
                    trackWidth,
                    barHeight);

                var barWidth = Math.Max(
                    5,
                    (int)(trackWidth *
                        (item.Value / maximum)));

                using var barBrush = new SolidBrush(accent);

                graphics.FillRectangle(
                    barBrush,
                    labelWidth,
                    y + 2,
                    barWidth,
                    barHeight);

                graphics.DrawString(
                    $"{item.Value:N0} 单",
                    valueFont,
                    barBrush,
                    labelWidth + trackWidth + 8,
                    y + 3);
            }
        };

        return panel;
    }

    private static void DrawChartGrid(
        Graphics graphics,
        int left,
        int top,
        int width,
        int height,
        double maximum)
    {
        using var gridPen = new Pen(
            Color.FromArgb(232, 237, 244));

        using var textFont = CreateFont(8);
        using var textBrush = new SolidBrush(
            Color.FromArgb(145, 156, 173));

        const int lines = 4;

        for (var index = 0; index <= lines; index++)
        {
            var y = top + height * index / lines;

            graphics.DrawLine(
                gridPen,
                left,
                y,
                left + width,
                y);

            var value = maximum *
                (lines - index) /
                lines;

            var label = value.ToString(
                "0",
                CultureInfo.InvariantCulture);

            graphics.DrawString(
                label,
                textFont,
                textBrush,
                2,
                y - 7);
        }
    }

    private static void DrawCenteredText(
        Graphics graphics,
        string text,
        Font font,
        Brush brush,
        float centerX,
        float centerY)
    {
        var textSize = graphics.MeasureString(text, font);

        graphics.DrawString(
            text,
            font,
            brush,
            centerX - textSize.Width / 2,
            centerY - textSize.Height / 2);
    }

    private static void DrawCardBorder(
        Graphics graphics,
        Control card)
    {
        using var borderPen = new Pen(
            Color.FromArgb(228, 234, 242));

        graphics.DrawRectangle(
            borderPen,
            0,
            0,
            card.Width - 1,
            card.Height - 1);
    }

    private static string FormatMoney(double value)
    {
        return value >= 10000
            ? $"{value / 10000:0.0}万"
            : $"￥{value:N0}";
    }

    private static Font CreateFont(
        float size,
        FontStyle style = FontStyle.Regular) =>
        new("Microsoft YaHei UI", size, style);

    private record PurchaseSummaryItem(
        string Title,
        string Value,
        string Description,
        string AccentColor,
        string Tag);

    private record PurchaseChartItem(
        string Name,
        double Value);
}