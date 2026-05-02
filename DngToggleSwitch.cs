using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace DngCommon;

[ToolboxItem(true)]
public class DngToggleSwitch : Control
{
    private bool _checked;
    private bool _hovered;

    private static readonly Color _offColor  = Color.FromArgb(203, 213, 225);
    private static readonly Color _offHover  = Color.FromArgb(180, 192, 208);
    private static readonly Color _knobColor = Color.White;

    [DefaultValue(false)]
    public bool Checked
    {
        get => _checked;
        set
        {
            if (_checked == value) return;
            _checked = value;
            Invalidate();
            CheckedChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    public event EventHandler? CheckedChanged;

    public DngToggleSwitch()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
        Size      = new Size(52, 26);
        Cursor    = Cursors.Hand;
        BackColor = Color.Transparent;
    }

    protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); _hovered = true;  Invalidate(); }
    protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _hovered = false; Invalidate(); }
    protected override void OnClick(EventArgs e)      { base.OnClick(e); Checked = !Checked; }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        int w = Width, h = Height;
        int r = h / 2;

        var trackColor = _checked
            ? (_hovered ? DngTheme.AccentHover : DngTheme.Accent)
            : (_hovered ? _offHover : _offColor);

        using var track = BuildPill(0, 0, w, h);
        using var trackBrush = new SolidBrush(trackColor);
        g.FillPath(trackBrush, track);

        int kSize = h - 6;
        int kx    = _checked ? w - kSize - 3 : 3;
        var kRect = new Rectangle(kx, 3, kSize, kSize);

        using var knobBrush = new SolidBrush(_knobColor);
        using var knobPen   = new Pen(Color.FromArgb(25, 0, 0, 0));
        g.FillEllipse(knobBrush, kRect);
        g.DrawEllipse(knobPen, kRect);
    }

    private static GraphicsPath BuildPill(int x, int y, int w, int h)
    {
        int r = h / 2;
        var path = new GraphicsPath();
        path.AddArc(x, y, r * 2, h, 90, 180);
        path.AddArc(x + w - r * 2, y, r * 2, h, 270, 180);
        path.CloseFigure();
        return path;
    }
}
