using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace DngCommon;

public enum ButtonStyle { Primary, Success, Danger, Warning, Ghost, Dark, Secondary }

[ToolboxItem(true)]
public class DngButton : Button
{
    private ButtonStyle _colorStyle = ButtonStyle.Primary;
    private int  _radius    = 5;
    private bool _isHover;
    private bool _isPressed;

    [Category("DNG Common")]
    [Description("버튼 색상 스타일")]
    public ButtonStyle ColorStyle
    {
        get => _colorStyle;
        set { _colorStyle = value; Invalidate(); }
    }

    [Category("DNG Common")]
    [Description("모서리 둥글기 (0 = 직각)")]
    public int CornerRadius
    {
        get => _radius;
        set { _radius = value; Invalidate(); }
    }

    public DngButton()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        Font   = new Font("Segoe UI", 9f, FontStyle.Regular);
        Cursor = Cursors.Hand;
        Size   = new Size(90, 28);
    }

    protected override void OnMouseEnter(EventArgs e) { _isHover   = true;  Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _isHover   = false; _isPressed = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs e) { _isPressed = true;  Invalidate(); base.OnMouseDown(e); }
    protected override void OnMouseUp(MouseEventArgs e)   { _isPressed = false; Invalidate(); base.OnMouseUp(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode     = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        var rect = new Rectangle(0, 0, Width - 1, Height - 1);
        using var path = RoundedRect(rect, _radius);

        if (!Enabled)
        {
            using var disabledFill = new SolidBrush(DngTheme.DividerColor);
            using var disabledBorder = new Pen(DngTheme.Border, 1f);
            using var disabledText = new SolidBrush(DngTheme.TextDisabled);
            g.FillPath(disabledFill, path);
            g.DrawPath(disabledBorder, path);
            var sf2 = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString(Text, Font, disabledText, new RectangleF(0, 0, Width, Height), sf2);
            return;
        }

        var p = GetPalette();
        Color face = _isPressed ? p.Pressed : (_isHover ? p.Hover : p.Face);

        using var faceBrush = new SolidBrush(face);
        using var borderPen = new Pen(p.Border, 1f);
        g.FillPath(faceBrush, path);
        g.DrawPath(borderPen, path);

        // Image + Text 나란히 배치
        if (Image != null)
        {
            int gap    = 4;
            var sf3    = new StringFormat { LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter };
            SizeF textSz = g.MeasureString(Text, Font);
            int totalW = Image.Width + gap + (int)textSz.Width;
            int ix     = (Width - totalW) / 2;
            int iy     = (Height - Image.Height) / 2;
            g.DrawImage(Image, new Rectangle(ix, iy, Image.Width, Image.Height));
            var textRectF = new RectangleF(ix + Image.Width + gap, 0, textSz.Width + 4, Height);
            using var imgTextBrush = new SolidBrush(p.Text);
            g.DrawString(Text, Font, imgTextBrush, textRectF, sf3);
        }
        else
        {
            var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            using var textBrush = new SolidBrush(p.Text);
            g.DrawString(Text, Font, textBrush, new RectangleF(0, 0, Width, Height), sf);
        }
    }

    private (Color Face, Color Hover, Color Pressed, Color Border, Color Text) GetPalette() =>
        _colorStyle switch
        {
            ButtonStyle.Success   => DngTheme.BtnSuccess,
            ButtonStyle.Danger    => DngTheme.BtnDanger,
            ButtonStyle.Warning   => DngTheme.BtnWarning,
            ButtonStyle.Ghost     => DngTheme.BtnGhost,
            ButtonStyle.Dark      => DngTheme.BtnDark,
            ButtonStyle.Secondary => DngTheme.BtnSecondary,
            _                     => DngTheme.BtnPrimary,
        };

    private static GraphicsPath RoundedRect(Rectangle r, int radius)
    {
        if (radius <= 0)
        {
            var p = new GraphicsPath();
            p.AddRectangle(r);
            return p;
        }
        int d    = radius * 2;
        var path = new GraphicsPath();
        path.AddArc(r.X,           r.Y,           d, d, 180, 90);
        path.AddArc(r.Right - d,   r.Y,           d, d, 270, 90);
        path.AddArc(r.Right - d,   r.Bottom - d,  d, d, 0,   90);
        path.AddArc(r.X,           r.Bottom - d,  d, d, 90,  90);
        path.CloseFigure();
        return path;
    }
}
