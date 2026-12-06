using Krypton.Toolkit;

namespace myclient.Views;

internal static class PageDesignFactory
{
    public static KryptonPanel CreateHeader(
        string title,
        string subtitle,
        out KryptonLabel titleLabel,
        out KryptonLabel subtitleLabel)
    {
        var panel = new KryptonPanel
        {
            Dock = DockStyle.Top,
            Height = 108,
            StateCommon =
            {
                Color1 = Color.White,
                ColorStyle = PaletteColorStyle.Solid
            }
        };

        titleLabel = CreateLabel(
            title,
            new Rectangle(32, 12, 700, 48),
            21,
            Color.FromArgb(28, 45, 75),
            PaletteRelativeAlign.Near);

        subtitleLabel = CreateLabel(
            subtitle,
            new Rectangle(34, 64, 700, 26),
            10.5f,
            Color.FromArgb(112, 124, 143),
            PaletteRelativeAlign.Near);

        panel.Controls.AddRange([titleLabel, subtitleLabel]);
        return panel;
    }

    public static KryptonTextBox CreateTextBox(int left, int top)
    {
        var textBox = new KryptonTextBox
        {
            Location = new Point(left, top),
            Size = new Size(440, 38)
        };

        textBox.StateCommon.Border.Rounding = 6;
        textBox.StateCommon.Border.Color1 =
            Color.FromArgb(200, 210, 225);

        return textBox;
    }

    public static KryptonLabel CreateFieldLabel(
        string text,
        int left,
        int top)
    {
        return new KryptonLabel
        {
            Text = text,
            AutoSize = false,
            Bounds = new Rectangle(left, top, 440, 24)
        };
    }

    public static KryptonLabel CreateCenteredLabel(
        string text,
        Rectangle bounds,
        float fontSize,
        Color color)
    {
        return CreateLabel(
            text,
            bounds,
            fontSize,
            color,
            PaletteRelativeAlign.Center);
    }

    public static void StylePrimaryButton(KryptonButton button)
    {
        button.StateCommon.Border.Rounding = 10;
        button.StateCommon.Back.Color1 = Color.FromArgb(91, 158, 235);
        button.StateCommon.Back.Color2 = Color.FromArgb(91, 158, 235);
        button.StateCommon.Content.ShortText.Color1 = Color.White;
        button.StateCommon.Content.ShortText.Font =
            new Font("Microsoft YaHei UI", 11, FontStyle.Bold);

        button.StateTracking.Back.Color1 = Color.FromArgb(64, 137, 221);
        button.StateTracking.Back.Color2 = Color.FromArgb(64, 137, 221);
    }

    public static void StyleSecondaryButton(KryptonButton button)
    {
        button.StateCommon.Border.Rounding = 10;
        button.StateCommon.Back.Color1 = Color.FromArgb(31, 78, 160);
        button.StateCommon.Back.Color2 = Color.FromArgb(31, 78, 160);
        button.StateCommon.Content.ShortText.Color1 = Color.White;
        button.StateCommon.Content.ShortText.Font =
            new Font("Microsoft YaHei UI", 11, FontStyle.Bold);

        button.StateTracking.Back.Color1 = Color.FromArgb(25, 65, 135);
        button.StateTracking.Back.Color2 = Color.FromArgb(25, 65, 135);
    }

    public static void StyleLinkButton(KryptonButton button)
    {
        button.StateCommon.Border.Draw = InheritBool.False;
        button.StateCommon.Back.Color1 = Color.Transparent;
        button.StateCommon.Back.Color2 = Color.Transparent;
        button.StateCommon.Content.ShortText.Color1 =
            Color.FromArgb(48, 104, 197);
    }

    private static KryptonLabel CreateLabel(
        string text,
        Rectangle bounds,
        float fontSize,
        Color color,
        PaletteRelativeAlign horizontalAlignment)
    {
        var label = new KryptonLabel
        {
            Text = text,
            AutoSize = false,
            Bounds = bounds
        };

        label.StateCommon.ShortText.Font =
            new Font("Microsoft YaHei UI", fontSize, FontStyle.Bold);
        label.StateCommon.ShortText.Color1 = color;
        label.StateCommon.ShortText.TextH = horizontalAlignment;
        label.StateCommon.ShortText.TextV = PaletteRelativeAlign.Center;

        return label;
    }
}