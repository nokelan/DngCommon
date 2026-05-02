using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace DngCommon;

[ToolboxItem(true)]
public class DngComboBox : ComboBox
{
    private bool _focused;


    public DngComboBox()
    {
        DrawMode = DrawMode.OwnerDrawFixed;
        FlatStyle = FlatStyle.Flat;
        ItemHeight = 20;
        Font = new Font("Segoe UI", 9f);
        BackColor = Color.White;
    }

    protected override void OnGotFocus(EventArgs e)  { _focused = true;  Invalidate(); base.OnGotFocus(e); }
    protected override void OnLostFocus(EventArgs e) { _focused = false; Invalidate(); base.OnLostFocus(e); }

    protected override void OnDrawItem(DrawItemEventArgs e)
    {
        if (e.Index < 0) return;

        var g = e.Graphics;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        bool isSelected = (e.State & DrawItemState.Selected) != 0;
        Color back = isSelected ? DngTheme.GridSelectBack : DngTheme.Surface;
        Color fore = ForeColor;

        using var backBrush = new SolidBrush(back);
        g.FillRectangle(backBrush, e.Bounds);

        if (isSelected)
        {
            using var accentBrush = new SolidBrush(DngTheme.Accent);
            g.FillRectangle(accentBrush, new Rectangle(e.Bounds.X, e.Bounds.Y, 3, e.Bounds.Height));
        }

        string text = Items[e.Index]?.ToString() ?? "";
        var sf = new StringFormat { LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter };
        var textRect = new RectangleF(e.Bounds.X + 6, e.Bounds.Y, e.Bounds.Width - 8, e.Bounds.Height);
        using var textBrush = new SolidBrush(fore);
        g.DrawString(text, Font, textBrush, textRect, sf);
    }

    protected override void WndProc(ref Message m)
    {
        base.WndProc(ref m);
        if (m.Msg == 0x000F) // WM_PAINT
            DrawBorderAndArrow();
    }

    private void DrawBorderAndArrow()
    {
        using var g = Graphics.FromHwnd(Handle);
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var borderColor = _focused ? DngTheme.Accent : DngTheme.Border;
        float bw = _focused ? 2f : 1f;
        using var pen = new Pen(borderColor, bw);
        g.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);

        int btnW = 18;
        var btnRect = new Rectangle(Width - btnW - 1, 1, btnW, Height - 2);
        using var btnBrush = new SolidBrush(DngTheme.SurfaceAlt);
        g.FillRectangle(btnBrush, btnRect);

        using var sepPen = new Pen(DngTheme.Border, 1f);
        g.DrawLine(sepPen, btnRect.X, btnRect.Y + 2, btnRect.X, btnRect.Bottom - 2);

        int cx = btnRect.X + btnRect.Width / 2;
        int cy = btnRect.Y + btnRect.Height / 2;
        var arrowPts = new Point[]
        {
            new(cx - 4, cy - 2),
            new(cx + 4, cy - 2),
            new(cx,     cy + 3),
        };
        using var arrowBrush = new SolidBrush(DngTheme.TextSecondary);
        g.FillPolygon(arrowBrush, arrowPts);
    }
}
