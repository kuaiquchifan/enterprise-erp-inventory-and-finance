using System.ComponentModel;

namespace myclient.Views.Modules;

/// <summary>
/// 基础资料导航及统计页面。
/// </summary>
public class BasicDataPage : UserControl
{
    private readonly FlowLayoutPanel _contentPanel;
    private readonly TableLayoutPanel _summaryPanel;

    private static readonly BasicDataGroup[] Groups =
    [
        new(
            "商品管理",
            "#5B9EEB",
            BasicDataDisplayType.Table,
            [
                new("商品档案", 1286),
                new("商品分类", 36),
                new("商品品牌", 68),
                new("商品规格", 124)
            ]),

        new(
            "往来单位",
            "#4AB0A5",
            BasicDataDisplayType.BarChart,
            [
                new("客户管理", 386),
                new("供应商管理", 152),
                new("联系人管理", 627)
            ]),

        new(
            "仓储资料",
            "#8B7EE8",
            BasicDataDisplayType.BarChart,
            [
                new("仓库管理", 12),
                new("库区管理", 48),
                new("库位管理", 320)
            ]),

        new(
            "组织架构",
            "#E39A55",
            BasicDataDisplayType.Table,
            [
                new("公司管理", 3),
                new("部门管理", 28),
                new("员工管理", 246),
                new("岗位管理", 65)
            ]),

        new(
            "计量单位",
            "#5AA66F",
            BasicDataDisplayType.BarChart,
            [
                new("单位管理", 42),
                new("单位换算", 126)
            ]),

        new(
            "财务资料",
            "#D66D7C",
            BasicDataDisplayType.Table,
            [
                new("会计科目", 168),
                new("币种管理", 18),
                new("汇率管理", 36),
                new("结算方式", 12)
            ])
    ];

    public BasicDataPage()
    {
        SetStyle(
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.UserPaint,
            true);

        UpdateStyles();
        SuspendLayout();

        Dock = DockStyle.Fill;
        BackColor = Color.FromArgb(244, 247, 252);

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Padding = new Padding(0),
            BackColor = Color.FromArgb(244, 247, 252)
        };

        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 160));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        _summaryPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = Groups.Length,
            RowCount = 1,
            Padding = new Padding(0, 0, 0, 16)
        };

        for (var index = 0; index < Groups.Length; index++)
            _summaryPanel.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100f / Groups.Length));

        foreach (var group in Groups)
            _summaryPanel.Controls.Add(
                CreateSummaryCard(group),
                _summaryPanel.Controls.Count,
                0);

        _contentPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            WrapContents = false,
            FlowDirection = FlowDirection.TopDown,
            BackColor = Color.FromArgb(244, 247, 252),
            Padding = new Padding(0, 0, 0, 24)
        };

        _contentPanel.SuspendLayout();

        foreach (var group in Groups)
            _contentPanel.Controls.Add(CreateSection(group));

        root.Controls.Add(_summaryPanel, 0, 0);
        root.Controls.Add(_contentPanel, 0, 1);
        Controls.Add(root);

        HandleCreated += (_, _) => ResizeSections();
        _contentPanel.ClientSizeChanged += (_, _) => ResizeSections();

        _contentPanel.ResumeLayout(false);
        ResumeLayout(performLayout: false);
    }

    private static Control CreateSummaryCard(BasicDataGroup group)
    {
        var accentColor =
            ColorTranslator.FromHtml(group.AccentColor);

        var card = new Panel
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 12, 0),
            Padding = new Padding(16, 14, 12, 14),
            BackColor = Color.White
        };

        var accent = new Panel
        {
            Dock = DockStyle.Left,
            Width = 4,
            BackColor = accentColor
        };

        var title = new Label
        {
            Text = group.Title,
            Dock = DockStyle.Top,
            Height = 34,
            ForeColor = Color.FromArgb(112, 124, 143),
            Font = new Font("Microsoft YaHei UI", 10),
            TextAlign = ContentAlignment.MiddleLeft
        };

        var value = new Label
        {
            Text = group.TotalCount.ToString("N0"),
            Dock = DockStyle.Fill,
            ForeColor = Color.FromArgb(28, 45, 75),
            Font = new Font(
                "Microsoft YaHei UI",
                20,
                FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft
        };

        var detail = new Label
        {
            Text = $"共 {group.Items.Length} 个子项",
            Dock = DockStyle.Bottom,
            Height = 28,
            ForeColor = accentColor,
            Font = new Font("Microsoft YaHei UI", 9),
            TextAlign = ContentAlignment.MiddleLeft
        };

        var body = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(12, 0, 0, 0)
        };

        body.Controls.Add(value);
        body.Controls.Add(detail);
        body.Controls.Add(title);

        card.Controls.Add(body);
        card.Controls.Add(accent);

        return card;
    }

    private static Control CreateSection(BasicDataGroup group)
    {
        var section = new Panel
        {
            Margin = new Padding(0, 0, 0, 20),
            Padding = new Padding(20),
            BackColor = Color.White,
            Tag = group
        };

        var title = new Label
        {
            Text = group.Title,
            Dock = DockStyle.Top,
            Height = 44,
            ForeColor = Color.FromArgb(28, 45, 75),
            Font = CreateFont(14, FontStyle.Bold)
        };

        var description = new Label
        {
            Text = $"共 {group.Items.Length} 个资料子项，"
                + $"数据总计 {group.TotalCount:N0}",
            Dock = DockStyle.Top,
            Height = 28,
            ForeColor = Color.FromArgb(112, 124, 143),
            Font = CreateFont(10)
        };

        Control body = group.DisplayType switch
        {
            BasicDataDisplayType.Table => CreateTable(group),
            _ => CreateBarChart(
                group,
                ColorTranslator.FromHtml(group.AccentColor))
        };

        section.Controls.AddRange([body, description, title]);
        return section;
    }

    private static Font CreateFont(
    float size,
    FontStyle style = FontStyle.Regular) =>
    new("Microsoft YaHei UI", size, style);

    private static DataGridView CreateTable(
        BasicDataGroup group)
    {
        var table = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            AutoGenerateColumns = false,
            RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.None,
            CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal,
            GridColor = Color.FromArgb(230, 235, 242)
        };

        table.EnableHeadersVisualStyles = false;
        table.ColumnHeadersDefaultCellStyle.BackColor =
            Color.FromArgb(244, 247, 252);
        table.ColumnHeadersDefaultCellStyle.ForeColor =
            Color.FromArgb(72, 88, 112);
        table.ColumnHeadersDefaultCellStyle.Font =
            new Font(
                "Microsoft YaHei UI",
                10,
                FontStyle.Bold);
        table.ColumnHeadersHeight = 36;

        table.DefaultCellStyle.SelectionBackColor =
            Color.FromArgb(232, 241, 252);
        table.DefaultCellStyle.SelectionForeColor =
            Color.FromArgb(28, 45, 75);
        table.DefaultCellStyle.Font =
            new Font("Microsoft YaHei UI", 10);
        table.DefaultCellStyle.ForeColor =
            Color.FromArgb(45, 60, 82);
        table.RowTemplate.Height = 38;

        table.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "资料类型",
            DataPropertyName = nameof(BasicDataRow.Name),
            AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        });

        table.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "数据量",
            DataPropertyName = nameof(BasicDataRow.Count),
            Width = 120,
            DefaultCellStyle =
            {
                Format = "N0",
                Alignment = DataGridViewContentAlignment.MiddleRight
            }
        });

        table.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "状态",
            DataPropertyName = nameof(BasicDataRow.Status),
            Width = 120
        });

        table.DataSource = new BindingList<BasicDataRow>(
            group.Items
                .Select(item =>
                    new BasicDataRow(
                        item.Name,
                        item.Count,
                        "正常"))
                .ToList());

        return table;
    }

    private static FlowLayoutPanel CreateBarChart(
        BasicDataGroup group,
        Color accentColor)
    {
        var chart = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            BackColor = Color.White,
            Padding = new Padding(0, 8, 0, 0)
        };

        var maximum = Math.Max(
            1,
            group.Items.Max(item => item.Count));

        foreach (var item in group.Items)
            chart.Controls.Add(
                CreateBarRow(item, maximum, accentColor));

        chart.SizeChanged += (_, _) =>
        {
            foreach (var row in chart.Controls
                         .OfType<Panel>())
            {
                row.Width = Math.Max(100, chart.ClientSize.Width - 4);
            }
        };

        return chart;
    }

    private static Panel CreateBarRow(
        BasicDataItem item,
        int maximum,
        Color accentColor)
    {
        var row = new Panel
        {
            Height = 42,
            Margin = new Padding(0, 0, 0, 8)
        };

        var name = new Label
        {
            Text = item.Name,
            AutoSize = false,
            Bounds = new Rectangle(0, 0, 130, 36),
            ForeColor = Color.FromArgb(45, 60, 82),
            Font = new Font("Microsoft YaHei UI", 10),
            TextAlign = ContentAlignment.MiddleLeft
        };

        var track = new Panel
        {
            Bounds = new Rectangle(140, 8, 400, 22),
            BackColor = Color.FromArgb(238, 242, 247)
        };

        var bar = new Panel
        {
            Dock = DockStyle.Left,
            Width = Math.Max(
                6,
                (int)(track.Width * ((double)item.Count / maximum))),
            BackColor = accentColor
        };

        var value = new Label
        {
            Text = item.Count.ToString("N0"),
            AutoSize = false,
            Bounds = new Rectangle(550, 0, 90, 36),
            ForeColor = accentColor,
            Font = new Font(
                "Microsoft YaHei UI",
                10,
                FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleRight
        };

        track.Controls.Add(bar);
        row.Controls.Add(value);
        row.Controls.Add(track);
        row.Controls.Add(name);

        row.SizeChanged += (_, _) =>
        {
            var availableWidth =
                Math.Max(80, row.ClientSize.Width - 250);

            track.Width = availableWidth;
            bar.Width = Math.Max(
                6,
                (int)(availableWidth *
                    ((double)item.Count / maximum)));

            value.Left = track.Right + 10;
        };

        return row;
    }

    private void ResizeSections()
    {
        var width =
            Math.Max(520, _contentPanel.ClientSize.Width - 24);

        foreach (var section in _contentPanel.Controls
                    .OfType<Control>())
        {
            section.Width = width;

            if (section.Tag is BasicDataGroup group)
            {
                section.Height = group.DisplayType switch
                {
                    BasicDataDisplayType.BarChart =>
                        128 + group.Items.Length * 50,

                    BasicDataDisplayType.Table =>
                        128 + group.Items.Length * 42,

                    _ => 280
                };
            }
        }
    }

    private enum BasicDataDisplayType
    {
        Table,
        BarChart
    }

    private record BasicDataItem(
        string Name,
        int Count);

    private record BasicDataGroup(
        string Title,
        string AccentColor,
        BasicDataDisplayType DisplayType,
        BasicDataItem[] Items)
    {
        public int TotalCount => Items.Sum(item => item.Count);
    }

    private record BasicDataRow(
        string Name,
        int Count,
        string Status);
}