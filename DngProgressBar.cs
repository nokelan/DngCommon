using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace DngCommon;

[ToolboxItem(true)]
public class DngProgressBar : Control
{
    private int _value;
    private int _maximum = 100;
    private int _minimum;
    private ButtonStyle _colorStyle = ButtonStyle.Primary;
    private bool _showText = true;

    private static readonly Dictionary<ButtonStyle, (Color from, Color to)> _palettes = new()
    {
        [ButtonStyle.Primary]   = (Color.FromArgb(67,  97,  238), Color.FromArgb(99,  125, 245)),
        [ButtonStyle.Success]   = (Color.FromArgb(34,  197, 94),  Color.FromArgb(74,  222, 128)),
        [ButtonStyle.Danger]    = (Color.FromArgb(239, 68,  68),  Color.FromArgb(248, 113, 113)),
        [ButtonStyle.Warning]   = (Color.FromArgb(245, 158, 11),  Color.FromArgb(251, 191, 36)),
        [ButtonStyle.Ghost]     = (Color.FromArgb(100, 116, 139), Color.FromArgb(148, 163, 184)),
        [ButtonStyle.Dark]      = (Color.FromArgb(30,  41,  59),  Color.FromArgb(51,  65,  85)),
        [ButtonStyle.Secondary] = (Color.FromArgb(100, 116, 139), Color.FromArgb(148, 163, 184)),
    };

    [DefaultValue(ButtonStyle.Primary)]
    public ButtonStyle ColorStyle
    {
        get => _colorStyle;
        set { _colorStyle = value; Invalidate(); }
    }

    [DefaultValue(0)]
    public int Value
    {
        get => _value;
        set { _value = Math.Clamp(value, _minimum, _maximum); Invalidate(); }
    }

    [DefaultValue(100)]
    public int Maximum
    {
        get => _maximum;
        set { _maximum = Math.Max(value, _minimum + 1); Invalidate(); }
    }

    [DefaultValue(0)]
    public int Minimum
    {
        get => _minimum;
        set { _minimum = value; Invalidate(); }
    }

    [DefaultValue(true)]
    public bool ShowText
    {
        get => _showText;
        set { _showText = value; Invalidate(); }
    }

    public DngProgressBar()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
        Size      = new Size(200, 22);
        BackColor = Color.Transparent;
        Font      = new Font("Segoe UI", 7.5f, FontStyle.Bold);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var track = new Rectangle(0, 0, Width - 1, Height - 1);
        int radius = track.Height / 2;

        using var trackPath = RoundedPath(track, radius);
        using var trackBrush = new SolidBrush(DngTheme.DividerColor);
        g.FillPath(trackBrush, trackPath);

        double pct  = (double)(_value - _minimum) / (_maximum - _minimum);
        int    fillW = (int)(pct * track.Width);

        if (fillW > radius * 2)
        {
            var fillRect = new Rectangle(0, 0, fillW, track.Height);
            using var fillPath = RoundedPath(fillRect, radius);
            var (c1, c2) = _palettes[_colorStyle];
            using var brush = new LinearGradientBrush(
                new Rectangle(0, 0, Math.Max(fillW, 1), Math.Max(fillRect.Height, 1)),
                c1, c2, LinearGradientMode.Horizontal);
            g.FillPath(brush, fillPath);
        }

        if (_showText && Width > 40)
        {
            string txt = $"{(int)(pct * 100)}%";
            var fmt = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString(txt, Font, Brushes.White, track, fmt);
        }
    }

    private static GraphicsPath RoundedPath(Rectangle r, int radius)
    {
        int d = radius * 2;
        var path = new GraphicsPath();
        path.AddArc(r.X, r.Y, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }
}
