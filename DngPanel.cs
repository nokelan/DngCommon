using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace DngCommon;

[ToolboxItem(true)]
public class DngPanel : Panel
{
    private int    _radius        = 6;
    private Color  _borderColor   = DngTheme.Border;
    private Color  _shadowColor   = Color.FromArgb(30, 0, 0, 0);
    private string _title         = "";
    private bool   _showTitle     = false;
    private Color  _titleBack     = DngTheme.GridHeaderBack;
    private Color  _titleFore     = DngTheme.TextPrimary;

    private readonly Font _titleFont = new("Segoe UI", 9f, FontStyle.Bold);

    [Category("DNG Common")] [Description("모서리 둥글기")]
    public int CornerRadius { get => _radius; set { _radius = value; Invalidate(); } }

    [Category("DNG Common")]
    public Color BorderColor  { get => _borderColor; set { _borderColor = value; Invalidate(); } }

    [Category("DNG Common")] [Description("카드 상단 타이틀")]
    public string Title       { get => _title;  set { _title  = value; AdjustPadding(); Invalidate(); } }

    [Category("DNG Common")]
    public bool ShowTitle     { get => _showTitle; set { _showTitle = value; AdjustPadding(); Invalidate(); } }

    [Category("DNG Common")]
    public Color TitleBackColor { get => _titleBack; set { _titleBack = value; Invalidate(); } }
    [Category("DNG Common")]
    public Color TitleForeColor { get => _titleFore; set { _titleFore = value; Invalidate(); } }

    public DngPanel()
    {
        SetStyle(ControlStyles.ResizeRedraw | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);
        BackColor = Color.White;
        Padding = new Padding(8);
    }

    private void AdjustPadding()
    {
        int top = _showTitle && !string.IsNullOrEmpty(_title) ? 30 : 8;
        Padding = new Padding(8, top, 8, 8);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var shadow = new Rectangle(3, 3, Width - 4, Height - 4);
        var card   = new Rectangle(0, 0, Width - 4, Height - 4);

        using var shadowPath = RoundedRect(shadow, _radius);
        using var shadowBrush = new SolidBrush(_shadowColor);
        g.FillPath(shadowBrush, shadowPath);

        using var cardPath = RoundedRect(card, _radius);
        using var cardBrush = new SolidBrush(BackColor);
        g.FillPath(cardBrush, cardPath);

        if (_showTitle && !string.IsNullOrEmpty(_title))
        {
            var headerRect = new Rectangle(card.X, card.Y, card.Width, 28);
            using var hClip = RoundedRectTop(headerRect, _radius);
            using var hBrush = new SolidBrush(_titleBack);
            g.FillPath(hBrush, hClip);

            using var hLine = new Pen(DngTheme.Border, 1f);
            g.DrawLine(hLine, card.X + 1, 28, card.Right - 1, 28);

            var sf = new StringFormat { LineAlignment = StringAlignment.Center };
            using var titleBrush = new SolidBrush(_titleFore);
            g.DrawString(_title, _titleFont, titleBrush,
                new RectangleF(card.X + 10, card.Y, card.Width - 12, 28), sf);
        }

        using var borderPen = new Pen(_borderColor, 1f);
        g.DrawPath(borderPen, cardPath);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _titleFont.Dispose();
        base.Dispose(disposing);
    }

    private static GraphicsPath RoundedRect(Rectangle r, int radius)
    {
        int d = radius * 2;
        var p = new GraphicsPath();
        p.AddArc(r.X, r.Y, d, d, 180, 90);
        p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        p.CloseFigure();
        return p;
    }

    private static GraphicsPath RoundedRectTop(Rectangle r, int radius)
    {
        int d = radius * 2;
        var p = new GraphicsPath();
        p.AddArc(r.X, r.Y, d, d, 180, 90);
        p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        p.AddLine(r.Right, r.Bottom, r.X, r.Bottom);
        p.CloseFigure();
        return p;
    }
}
