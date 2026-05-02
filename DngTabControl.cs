using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace DngCommon;

[ToolboxItem(true)]
public class DngTabControl : TabControl
{
    private int  _hoveredIndex = -1;
    private Font? _boldFont;

    public DngTabControl()
    {
        DrawMode  = TabDrawMode.OwnerDrawFixed;
        ItemSize  = new Size(110, 36);
        Padding   = new Point(10, 6);
        Font      = new Font("Segoe UI", 9f);
        BackColor = DngTheme.SurfaceAlt;
        _boldFont = new Font("Segoe UI", 9f, FontStyle.Bold);
        ControlAdded += (_, _) => ApplyPageColors();
    }

    private void ApplyPageColors()
    {
        foreach (TabPage page in TabPages)
            page.BackColor = Color.White;
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        int prev = _hoveredIndex;
        _hoveredIndex = -1;
        for (int i = 0; i < TabCount; i++)
        {
            if (GetTabRect(i).Contains(e.Location)) { _hoveredIndex = i; break; }
        }
        if (_hoveredIndex != prev) Invalidate(new Rectangle(0, 0, Width, ItemSize.Height + 4));
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        if (_hoveredIndex != -1) { _hoveredIndex = -1; Invalidate(new Rectangle(0, 0, Width, ItemSize.Height + 4)); }
    }

    protected override void OnDrawItem(DrawItemEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        int i = e.Index;
        var rect = GetTabRect(i);
        bool selected = SelectedIndex == i;
        bool hovered  = _hoveredIndex == i && !selected;

        if (selected)
        {
            g.FillRectangle(Brushes.White, rect);
            using var accentBrush = new SolidBrush(DngTheme.Accent);
            g.FillRectangle(accentBrush, new Rectangle(rect.X + 2, rect.Bottom - 3, rect.Width - 4, 3));
        }
        else if (hovered)
        {
            using var hoverBrush = new SolidBrush(DngTheme.AccentLight);
            g.FillRectangle(hoverBrush, rect);
        }
        else
        {
            using var normalBrush = new SolidBrush(DngTheme.SurfaceAlt);
            g.FillRectangle(normalBrush, rect);
        }

        var fc   = selected ? DngTheme.Accent : DngTheme.TextSecondary;
        var font = selected ? (_boldFont ?? Font) : Font;
        var fmt  = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        using var textBrush = new SolidBrush(fc);
        g.DrawString(TabPages[i].Text, font, textBrush, rect, fmt);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _boldFont?.Dispose();
        base.Dispose(disposing);
    }
}
