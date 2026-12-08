using System.Drawing.Drawing2D;

namespace myclient.Views.Modules;

/// <summary>
/// 报表管理中心。
/// 顶部展示企业整体经营指标，下方按报表分类展示具体图表。
/// </summary>
public  class ReportsManagementPage : UserControl
{
    private readonly FlowLayoutPanel _categoryPanel;
    private readonly Panel _detailHost;
    private readonly Dictionary<string, Control> _detailPages = new();

    private Button? _selectedCategoryButton;

    private static readonly ReportSummary[] Summaries =
    [
        new(
            "本月销售额",
            "￥3,286,800",
            "较上月增长 18.6%",
            "#5B9EEB"),

        new(
            "本月采购额",
            "￥2,186,500",
            "较上月增长 8.2%",
            "#4AB0A5"),

        new(
            "本月净利润",
            "￥862,360",
            "净利率 26.2%",
            "#8B7EE8"),

        new(
            "库存总货值",
            "￥8,286,500",
            "库存周转率 4.8",
            "#E39A55")
    ];

    private static readonly ReportCategory[] Categories =
    [
        new(
            "经营综合分析",
            "#5B9EEB",
            [
                new(
                    "经营驾驶舱",
                    "万元",
                    "销售额",
                    "采购额",
                    "利润",
                    [
                        new("销售收入", 328.68m),
                        new("采购成本", 218.65m),
                        new("运营费用", 86.52m),
                        new("净利润", 86.24m)
                    ]),

                new(
                    "经营趋势分析",
                    "万元",
                    "本月经营额",
                    "月度均值",
                    "最高月份",
                    [
                        new("一月", 246.8m),
                        new("二月", 268.5m),
                        new("三月", 295.2m),
                        new("四月", 328.68m)
                    ])
            ]),

        new(
            "销售报表",
            "#4AB0A5",
            [
                new(
                    "销售统计",
                    "万元",
                    "销售总额",
                    "业务均值",
                    "最高业务",
                    [
                        new("线上销售", 168.6m),
                        new("线下销售", 86.2m),
                        new("经销销售", 48.8m),
                        new("其他销售", 25.08m)
                    ]),

                new(
                    "商品销售排名",
                    "万元",
                    "销售总额",
                    "商品均值",
                    "销售冠军",
                    [
                        new("智能设备", 128.6m),
                        new("办公设备", 96.8m),
                        new("耗材配件", 62.5m),
                        new("服务产品", 40.78m)
                    ]),

                new(
                    "客户销售分析",
                    "万元",
                    "客户销售总额",
                    "客户均值",
                    "最大客户",
                    [
                        new("重点客户", 142.6m),
                        new("普通客户", 98.2m),
                        new("新客户", 56.8m),
                        new("长期客户", 31.08m)
                    ])
            ]),

        new(
            "采购报表",
            "#8B7EE8",
            [
                new(
                    "采购统计",
                    "万元",
                    "采购总额",
                    "采购均值",
                    "最大采购项",
                    [
                        new("生产物料", 108.6m),
                        new("办公物料", 42.8m),
                        new("设备采购", 38.5m),
                        new("其他采购", 28.75m)
                    ]),

                new(
                    "供应商采购排名",
                    "万元",
                    "采购总额",
                    "供应商均值",
                    "采购量最大",
                    [
                        new("华南供应商", 82.6m),
                        new("华东供应商", 58.8m),
                        new("华北供应商", 46.2m),
                        new("西南供应商", 31.05m)
                    ]),

                new(
                    "采购价格分析",
                    "%",
                    "价格综合水平",
                    "平均涨幅",
                    "最大涨幅",
                    [
                        new("原材料", 8.6m),
                        new("电子元件", 6.2m),
                        new("包装材料", 3.8m),
                        new("办公耗材", 1.5m)
                    ])
            ]),

        new(
            "库存报表",
            "#E39A55",
            [
                new(
                    "库存汇总",
                    "万元",
                    "库存总值",
                    "仓库均值",
                    "最高仓库",
                    [
                        new("总仓", 386.8m),
                        new("华东仓", 186.5m),
                        new("华南仓", 162.3m),
                        new("华北仓", 93.05m)
                    ]),

                new(
                    "库存周转分析",
                    "次",
                    "总周转次数",
                    "平均周转",
                    "最高周转",
                    [
                        new("电子设备", 7.8m),
                        new("办公用品", 5.6m),
                        new("耗材配件", 4.2m),
                        new("设备备件", 2.8m)
                    ]),

                new(
                    "库存预警分析",
                    "项",
                    "预警总数",
                    "类别均值",
                    "最多预警",
                    [
                        new("库存不足", 26m),
                        new("库存积压", 18m),
                        new("临期商品", 16m),
                        new("批次异常", 8m)
                    ]),

                new(
                    "库存盘点差异",
                    "万元",
                    "差异总额",
                    "平均差异",
                    "最大差异",
                    [
                        new("总仓", 8.6m),
                        new("华东仓", 6.2m),
                        new("华南仓", 4.8m),
                        new("华北仓", 2.1m)
                    ])
            ]),

        new(
            "财务报表",
            "#D66D7C",
            [
                new(
                    "利润分析",
                    "万元",
                    "利润总额",
                    "业务均值",
                    "利润最高",
                    [
                        new("销售利润", 96.8m),
                        new("服务利润", 42.6m),
                        new("投资收益", 18.2m),
                        new("其他收益", 8.63m)
                    ]),

                new(
                    "资金收支分析",
                    "万元",
                    "资金总额",
                    "项目均值",
                    "最大项目",
                    [
                        new("经营收入", 328.68m),
                        new("经营支出", 218.65m),
                        new("投资支出", 42.8m),
                        new("筹资收入", 28.6m)
                    ]),

                new(
                    "应收账款分析",
                    "万元",
                    "应收总额",
                    "客户均值",
                    "最大应收",
                    [
                        new("30天以内", 186.5m),
                        new("31-60天", 82.6m),
                        new("61-90天", 42.8m),
                        new("90天以上", 16.75m)
                    ]),

                new(
                    "应付账款分析",
                    "万元",
                    "应付总额",
                    "供应商均值",
                    "最大应付",
                    [
                        new("30天以内", 92.6m),
                        new("31-60天", 48.2m),
                        new("61-90天", 21.8m),
                        new("90天以上", 5.92m)
                    ])
            ]),

        new(
            "客户分析",
            "#4F9CA8",
            [
                new(
                    "客户价值分析",
                    "万元",
                    "客户总价值",
                    "客户均值",
                    "最高价值",
                    [
                        new("战略客户", 168.6m),
                        new("核心客户", 126.8m),
                        new("成长客户", 82.5m),
                        new("潜力客户", 46.2m)
                    ]),

                new(
                    "客户复购分析",
                    "%",
                    "综合复购指标",
                    "平均复购",
                    "最高复购",
                    [
                        new("战略客户", 82.6m),
                        new("核心客户", 68.2m),
                        new("普通客户", 42.8m),
                        new("新客户", 26.5m)
                    ])
            ]),

        new(
            "供应商分析",
            "#5AA66F",
            [
                new(
                    "供应商绩效",
                    "分",
                    "绩效总分",
                    "平均绩效",
                    "最佳绩效",
                    [
                        new("交付及时率", 96m),
                        new("质量合格率", 94m),
                        new("服务评分", 89m),
                        new("价格评分", 86m)
                    ]),

                new(
                    "采购价格对比",
                    "万元",
                    "价格总额",
                    "平均报价",
                    "最高报价",
                    [
                        new("供应商A", 42.8m),
                        new("供应商B", 46.5m),
                        new("供应商C", 39.6m),
                        new("供应商D", 44.2m)
                    ])
            ]),

        new(
            "商品分析",
            "#667FEA",
            [
                new(
                    "商品销售分析",
                    "万元",
                    "商品销售总额",
                    "商品均值",
                    "销售最高",
                    [
                        new("畅销商品", 186.5m),
                        new("常规商品", 98.6m),
                        new("新商品", 62.8m),
                        new("滞销商品", 18.2m)
                    ]),

                new(
                    "商品毛利分析",
                    "%",
                    "综合毛利指标",
                    "平均毛利率",
                    "最高毛利率",
                    [
                        new("畅销商品", 38.6m),
                        new("常规商品", 28.5m),
                        new("新商品", 32.8m),
                        new("服务商品", 52.6m)
                    ])
            ]),

        new(
            "费用分析",
            "#C487D3",
            [
                new(
                    "部门费用分析",
                    "万元",
                    "费用总额",
                    "部门均值",
                    "费用最高",
                    [
                        new("销售部", 28.6m),
                        new("采购部", 18.5m),
                        new("行政部", 16.2m),
                        new("研发部", 22.8m)
                    ]),

                new(
                    "费用类别分析",
                    "万元",
                    "费用总额",
                    "类别均值",
                    "最大类别",
                    [
                        new("人工费用", 36.8m),
                        new("营销费用", 28.6m),
                        new("办公费用", 12.5m),
                        new("差旅费用", 8.62m)
                    ])
            ]),

        new(
            "员工业绩",
            "#45AAB2",
            [
                new(
                    "销售人员业绩",
                    "万元",
                    "销售总业绩",
                    "人员均值",
                    "业绩最高",
                    [
                        new("销售一组", 128.6m),
                        new("销售二组", 98.5m),
                        new("销售三组", 62.8m),
                        new("销售四组", 38.78m)
                    ]),

                new(
                    "部门业绩分析",
                    "%",
                    "综合完成指标",
                    "平均完成率",
                    "最高完成率",
                    [
                        new("销售部", 108.6m),
                        new("采购部", 96.2m),
                        new("财务部", 92.8m),
                        new("运营部", 89.5m)
                    ])
            ])
    ];

    private static readonly Color[] ChartColors =
    [
        Color.FromArgb(91, 158, 235),
        Color.FromArgb(74, 176, 165),
        Color.FromArgb(139, 126, 232),
        Color.FromArgb(227, 154, 85),
        Color.FromArgb(214, 109, 124),
        Color.FromArgb(79, 156, 168)
    ];

    public ReportsManagementPage()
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

        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 166));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 108));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        root.Controls.Add(CreateSummaryPanel(), 0, 0);

        _categoryPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            AutoScroll = false,
            BackColor = Color.Transparent,
            Margin = new Padding(0),
            Padding = new Padding(0, 2, 0, 8)
        };

        foreach (var category in Categories)
        {
            var button = CreateCategoryButton(category);
            button.Click += (_, _) =>
                ShowCategory(category, button);

            _categoryPanel.Controls.Add(button);
        }

        root.Controls.Add(_categoryPanel, 0, 1);

        _detailHost = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(244, 247, 252),
            Margin = new Padding(0),
            Padding = new Padding(0)
        };

        root.Controls.Add(_detailHost, 0, 2);
        Controls.Add(root);

        ShowCategory(Categories[0]);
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

    private static Control CreateSummaryCard(ReportSummary summary)
    {
        var accent = ColorTranslator.FromHtml(summary.AccentColor);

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
            Text = summary.Description,
            Dock = DockStyle.Fill,
            ForeColor = accent,
            Font = CreateFont(9),
            TextAlign = ContentAlignment.MiddleLeft
        });

        body.Controls.Add(new Label
        {
            Text = summary.Value,
            Dock = DockStyle.Top,
            Height = 50,
            ForeColor = Color.FromArgb(28, 45, 75),
            Font = CreateFont(18, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft
        });

        body.Controls.Add(new Label
        {
            Text = summary.Title,
            Dock = DockStyle.Top,
            Height = 30,
            ForeColor = Color.FromArgb(112, 124, 143),
            Font = CreateFont(10),
            TextAlign = ContentAlignment.MiddleLeft
        });

        card.Controls.Add(body);
        card.Controls.Add(accentBar);

        return card;
    }

    private static Button CreateCategoryButton(
        ReportCategory category)
    {
        var button = new Button
        {
            Text = category.Title,
            Width = 126,
            Height = 40,
            Margin = new Padding(0, 0, 10, 8),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.White,
            ForeColor = Color.FromArgb(72, 88, 112),
            Font = CreateFont(10, FontStyle.Bold),
            Cursor = Cursors.Hand,
            Tag = category
        };

        button.FlatAppearance.BorderSize = 1;
        button.FlatAppearance.BorderColor =
            Color.FromArgb(220, 227, 237);

        return button;
    }

    private void ShowCategory(
        ReportCategory category,
        Button? button = null)
    {
        button ??= _categoryPanel.Controls
            .OfType<Button>()
            .FirstOrDefault(item =>
                item.Tag is ReportCategory reportCategory &&
                reportCategory.Title == category.Title);

        SetSelectedCategoryButton(button);

        _detailHost.SuspendLayout();

        try
        {
            if (!_detailPages.TryGetValue(
                    category.Title,
                    out var page))
            {
                page = new ReportCategoryPage(category);
                page.Dock = DockStyle.Fill;
                page.Visible = false;

                _detailHost.Controls.Add(page);
                _detailPages.Add(category.Title, page);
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

    private void SetSelectedCategoryButton(Button? button)
    {
        if (_selectedCategoryButton is not null)
        {
            _selectedCategoryButton.BackColor = Color.White;
            _selectedCategoryButton.ForeColor =
                Color.FromArgb(72, 88, 112);
            _selectedCategoryButton.FlatAppearance.BorderColor =
                Color.FromArgb(220, 227, 237);
        }

        if (button?.Tag is not ReportCategory category)
            return;

        var accent = ColorTranslator.FromHtml(
            category.AccentColor);

        button.BackColor = accent;
        button.ForeColor = Color.White;
        button.FlatAppearance.BorderColor = accent;

        _selectedCategoryButton = button;
    }

    private  class ReportCategoryPage : UserControl
    {
        private readonly ReportCategory _category;
        private readonly FlowLayoutPanel _reportPanel;
        private readonly Panel _reportHost;
        private readonly Dictionary<string, Control> _pages = new();

        private Button? _selectedReportButton;

        public ReportCategoryPage(ReportCategory category)
        {
            _category = category;

            Dock = DockStyle.Fill;
            BackColor = Color.FromArgb(244, 247, 252);

            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };

            root.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 58));

            root.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            _reportPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                AutoScroll = true,
                BackColor = Color.Transparent,
                Margin = new Padding(0),
                Padding = new Padding(0, 4, 0, 8)
            };

            foreach (var report in category.Reports)
            {
                var button = CreateReportButton(report);
                button.Click += (_, _) =>
                    ShowReport(report, button);

                _reportPanel.Controls.Add(button);
            }

            _reportHost = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };

            root.Controls.Add(_reportPanel, 0, 0);
            root.Controls.Add(_reportHost, 0, 1);

            Controls.Add(root);
            ShowReport(category.Reports[0]);
        }

        private static Button CreateReportButton(
            ReportDefinition report)
        {
            var button = new Button
            {
                Text = report.Title,
                Width = 140,
                Height = 38,
                Margin = new Padding(0, 0, 10, 0),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = Color.FromArgb(72, 88, 112),
                Font = CreateFont(9.5f),
                Cursor = Cursors.Hand,
                Tag = report
            };

            button.FlatAppearance.BorderSize = 1;
            button.FlatAppearance.BorderColor =
                Color.FromArgb(220, 227, 237);

            return button;
        }

        private void ShowReport(
            ReportDefinition report,
            Button? button = null)
        {
            button ??= _reportPanel.Controls
                .OfType<Button>()
                .FirstOrDefault(item =>
                    item.Tag is ReportDefinition value &&
                    value.Title == report.Title);

            SetSelectedReportButton(button);

            _reportHost.SuspendLayout();

            try
            {
                if (!_pages.TryGetValue(
                        report.Title,
                        out var page))
                {
                    page = CreateReportDetail(report);
                    page.Dock = DockStyle.Fill;
                    page.Visible = false;

                    _reportHost.Controls.Add(page);
                    _pages.Add(report.Title, page);
                }

                foreach (Control control in _reportHost.Controls)
                    control.Visible = ReferenceEquals(control, page);

                page.BringToFront();
            }
            finally
            {
                _reportHost.ResumeLayout(true);
            }
        }

        private void SetSelectedReportButton(Button? button)
        {
            if (_selectedReportButton is not null)
            {
                _selectedReportButton.BackColor = Color.White;
                _selectedReportButton.ForeColor =
                    Color.FromArgb(72, 88, 112);

                _selectedReportButton.FlatAppearance.BorderColor =
                    Color.FromArgb(220, 227, 237);
            }

            if (button is null)
                return;

            var accent = ColorTranslator.FromHtml(
                _category.AccentColor);

            button.BackColor = accent;
            button.ForeColor = Color.White;
            button.FlatAppearance.BorderColor = accent;

            _selectedReportButton = button;
        }

        private Control CreateReportDetail(
            ReportDefinition report)
        {
            var accent = ColorTranslator.FromHtml(
                _category.AccentColor);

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
                new ColumnStyle(SizeType.Percent, 64));

            root.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 36));

            root.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 70));

            root.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 130));

            root.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 350));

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
                Text =
                    $"{_category.Title} / {report.Title}",
                Dock = DockStyle.Fill,
                ForeColor = Color.FromArgb(28, 45, 75),
                Font = CreateFont(14, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            });

            root.Controls.Add(header, 0, 0);
            root.SetColumnSpan(header, 2);

            var metricPanel = CreateMetricPanel(report, accent);
            root.Controls.Add(metricPanel, 0, 1);
            root.SetColumnSpan(metricPanel, 2);

            root.Controls.Add(
                CreateChartCard(
                    $"{report.Title}数据对比",
                    "各业务维度数据对比",
                    CreateBarChart(report, accent)),
                0,
                2);

            root.Controls.Add(
                CreateChartCard(
                    $"{report.Title}数据占比",
                    "各业务维度占比分布",
                    CreateDonutChart(report)),
                1,
                2);

            return root;
        }

        private static Control CreateMetricPanel(
            ReportDefinition report,
            Color accent)
        {
            var panel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1,
                Margin = new Padding(0),
                Padding = new Padding(0, 0, 0, 10)
            };

            var total = report.Points.Sum(
                item => item.Value);

            var average = total / Math.Max(
                1,
                report.Points.Length);

            var maximum = report.Points.Max(
                item => item.Value);

            var metrics = new[]
            {
                new Metric(
                    report.TotalTitle,
                    FormatValue(total, report.Unit)),

                new Metric(
                    report.AverageTitle,
                    FormatValue(average, report.Unit)),

                new Metric(
                    report.MaximumTitle,
                    FormatValue(maximum, report.Unit))
            };

            for (var index = 0; index < metrics.Length; index++)
            {
                panel.ColumnStyles.Add(
                    new ColumnStyle(
                        SizeType.Percent,
                        100f / metrics.Length));

                var metric = metrics[index];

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
                    Text = metric.Value,
                    Dock = DockStyle.Fill,
                    ForeColor = accent,
                    Font = CreateFont(17, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleLeft
                });

                card.Controls.Add(new Label
                {
                    Text = metric.Title,
                    Dock = DockStyle.Top,
                    Height = 30,
                    ForeColor = Color.FromArgb(112, 124, 143),
                    Font = CreateFont(9.5f),
                    TextAlign = ContentAlignment.MiddleLeft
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
                Padding = new Padding(16)
            };

            card.Paint += (_, e) =>
                DrawBorder(e.Graphics, card.ClientRectangle);

            card.Controls.Add(chart);

            card.Controls.Add(new Label
            {
                Text = description,
                Dock = DockStyle.Top,
                Height = 26,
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
                Font = CreateFont(12, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            });

            chart.Dock = DockStyle.Fill;
            return card;
        }

        private static Control CreateBarChart(
            ReportDefinition report,
            Color accent)
        {
            var panel = new BufferedPanel();

            panel.Paint += (_, e) =>
            {
                var graphics = e.Graphics;
                graphics.SmoothingMode = SmoothingMode.AntiAlias;

                const int left = 130;
                const int right = 84;
                const int top = 12;
                const int rowHeight = 54;

                var availableWidth = Math.Max(
                    60,
                    panel.ClientSize.Width - left - right);

                var maximum = Math.Max(
                    1m,
                    report.Points.Max(item => item.Value));

                using var trackBrush = new SolidBrush(
                    Color.FromArgb(238, 242, 247));

                using var textBrush = new SolidBrush(
                    Color.FromArgb(72, 88, 112));

                using var valueBrush = new SolidBrush(accent);
                using var barBrush = new SolidBrush(accent);
                using var font = CreateFont(9);

                for (var index = 0;
                     index < report.Points.Length;
                     index++)
                {
                    var point = report.Points[index];
                    var y = top + index * rowHeight;

                    graphics.DrawString(
                        point.Name,
                        font,
                        textBrush,
                        0,
                        y + 5);

                    var track = new Rectangle(
                        left,
                        y + 5,
                        availableWidth,
                        22);

                    graphics.FillRectangle(trackBrush, track);

                    var width = Math.Max(
                        5,
                        (int)(availableWidth *
                            point.Value /
                            maximum));

                    graphics.FillRectangle(
                        barBrush,
                        left,
                        y + 5,
                        width,
                        22);

                    graphics.DrawString(
                        FormatValue(
                            point.Value,
                            report.Unit),
                        font,
                        valueBrush,
                        left + availableWidth + 8,
                        y + 4);
                }
            };

            return panel;
        }

        private static Control CreateDonutChart(
            ReportDefinition report)
        {
            var panel = new BufferedPanel();

            panel.Paint += (_, e) =>
            {
                var graphics = e.Graphics;
                graphics.SmoothingMode = SmoothingMode.AntiAlias;

                var total = report.Points.Sum(
                    item => item.Value);

                if (total <= 0)
                    return;

                var diameter = Math.Max(
                    100,
                    Math.Min(
                        panel.ClientSize.Width - 150,
                        panel.ClientSize.Height - 24));

                var bounds = new Rectangle(
                    8,
                    (panel.ClientSize.Height - diameter) / 2,
                    diameter,
                    diameter);

                var startAngle = -90f;

                for (var index = 0;
                     index < report.Points.Length;
                     index++)
                {
                    var sweep =
                        (float)(report.Points[index].Value /
                            total * 360m);

                    using var brush = new SolidBrush(
                        ChartColors[index % ChartColors.Length]);

                    graphics.FillPie(
                        brush,
                        bounds,
                        startAngle,
                        sweep);

                    startAngle += sweep;
                }

                var innerDiameter =
                    (int)(diameter * 0.58);

                var inner = new Rectangle(
                    bounds.Left +
                        (diameter - innerDiameter) / 2,
                    bounds.Top +
                        (diameter - innerDiameter) / 2,
                    innerDiameter,
                    innerDiameter);

                graphics.FillEllipse(Brushes.White, inner);

                using var centerFont =
                    CreateFont(12, FontStyle.Bold);

                using var centerBrush =
                    new SolidBrush(
                        Color.FromArgb(28, 45, 75));

                graphics.DrawString(
                    "占比",
                    centerFont,
                    centerBrush,
                    inner,
                    new StringFormat
                    {
                        Alignment = StringAlignment.Center,
                        LineAlignment = StringAlignment.Center
                    });

                var legendX = bounds.Right + 18;
                var legendY =
                    Math.Max(
                        10,
                        (panel.ClientSize.Height -
                            report.Points.Length * 34) / 2);

                using var legendFont = CreateFont(8.5f);
                using var legendBrush = new SolidBrush(
                    Color.FromArgb(72, 88, 112));

                for (var index = 0;
                     index < report.Points.Length;
                     index++)
                {
                    var y = legendY + index * 34;

                    using var colorBrush = new SolidBrush(
                        ChartColors[
                            index % ChartColors.Length]);

                    graphics.FillRectangle(
                        colorBrush,
                        legendX,
                        y + 4,
                        10,
                        10);

                    graphics.DrawString(
                        report.Points[index].Name,
                        legendFont,
                        legendBrush,
                        legendX + 16,
                        y);
                }
            };

            return panel;
        }
    }

    private static string FormatValue(
        decimal value,
        string unit)
    {
        if (unit == "%")
            return $"{value:N1}%";

        if (unit == "次")
            return $"{value:N1}次";

        if (unit == "分")
            return $"{value:N0}分";

        if (unit == "项")
            return $"{value:N0}项";

        if (unit == "单")
            return $"{value:N0}单";

        return unit switch
        {
            "万元" => $"{value:N2}万元",
            _ => $"{value:N0}{unit}"
        };
    }

    private static void DrawBorder(
        Graphics graphics,
        Rectangle rectangle)
    {
        using var pen = new Pen(
            Color.FromArgb(224, 230, 239));

        graphics.DrawRectangle(
            pen,
            rectangle.X,
            rectangle.Y,
            Math.Max(0, rectangle.Width - 1),
            Math.Max(0, rectangle.Height - 1));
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

    private  record ReportSummary(
        string Title,
        string Value,
        string Description,
        string AccentColor);

    private  record ReportCategory(
        string Title,
        string AccentColor,
        ReportDefinition[] Reports);

    private  record ReportDefinition(
        string Title,
        string Unit,
        string TotalTitle,
        string AverageTitle,
        string MaximumTitle,
        ReportPoint[] Points);

    private  record ReportPoint(
        string Name,
        decimal Value);

    private  record Metric(
        string Title,
        string Value);
}