
using myclient.Navigation;

namespace myclient.Views;

public partial class MainForm : Form, IPageHost
{
    private readonly IAppRouter _router;

    public MainForm(IAppRouter router)
    {
        _router = router;
        InitializeComponent();
        DoubleBuffered = true;
        _router.AttachHost(this);

        Load += OnLoadedAsync;
    }

    private async void OnLoadedAsync(object? sender, EventArgs e)
    {
        await _router.NavigateAsync(AppRoutes.Home);
    }

    public void DisplayPage(Control page)
    {
        page.Visible = false;
        page.Dock = DockStyle.Fill;

        var oldPages = pageHostPanel.Controls
            .Cast<Control>()
            .ToArray();

        pageHostPanel.SuspendLayout();

        try
        {
            pageHostPanel.Controls.Add(page);

            foreach (var oldPage in oldPages)
            {
                oldPage.Visible = false;
                pageHostPanel.Controls.Remove(oldPage);
            }
        }
        finally
        {
            pageHostPanel.ResumeLayout(performLayout: true);
        }

        page.BringToFront();
        page.Visible = true;
    }
}