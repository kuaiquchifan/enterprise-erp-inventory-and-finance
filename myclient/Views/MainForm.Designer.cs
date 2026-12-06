namespace myclient.Views;

partial class MainForm
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    /// 
    private Panel pageHostPanel = null!;
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        pageHostPanel = new Panel
        {
            Dock = DockStyle.Fill
        };

        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1440, 900);
        MinimumSize = new Size(1024, 720);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "企业 ERP 进销存与财务管理系统";

        Controls.Add(pageHostPanel);
    }

    #endregion
}
