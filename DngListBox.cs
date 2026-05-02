using System.ComponentModel;

namespace DngCommon;

[ToolboxItem(true)]
public class DngListBox : ListBox
{
    private int _hoveredIndex = -1;

    public DngListBox()
    {
        DrawMode = DrawMode.OwnerDrawFixed;
        ItemHeight = 22;
        BorderStyle = BorderStyle.FixedSingle;
        Font = new Font("Segoe UI", 9f);
        BackColor = DngTheme.Surface;
    }

    protected override void OnDrawItem(DrawItemEventArgs e)
    {
        if (e.Index < 0 || e.Index >= Items.Count) return;

        var g = e.Graphics;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        bool isSelected = (e.State & DrawItemState.Selected) != 0;
        bool isHovered  = e.Index == _hoveredIndex && !isSelected;

        Color backColor = isSelected ? DngTheme.GridSelectBack : isHovered ? DngTheme.AccentLight : DngTheme.Surface;

        using var backBrush = new SolidBrush(backColor);
        g.FillRectangle(backBrush, e.Bounds);

        if (isSelected)
        {
            using var accentBrush = new SolidBrush(DngTheme.Accent);
            g.FillRectangle(accentBrush, new Rectangle(e.Bounds.X, e.Bounds.Y, 3, e.Bounds.Height));
        }

        string text = Items[e.Index]?.ToString() ?? "";
        var textRect = new RectangleF(e.Bounds.X + 8, e.Bounds.Y, e.Bounds.Width - 10, e.Bounds.Height);
        var sf = new StringFormat { LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter };
        using var textBrush = new SolidBrush(ForeColor);
        g.DrawString(text, Font, textBrush, textRect, sf);
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        int idx = IndexFromPoint(e.Location);
        if (idx == _hoveredIndex) return;

        int prev = _hoveredIndex;
        _hoveredIndex = idx;
        InvalidateItem(prev);
        InvalidateItem(idx);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        int prev = _hoveredIndex;
        _hoveredIndex = -1;
        InvalidateItem(prev);
    }

    private void InvalidateItem(int index)
    {
        if (index < 0 || index >= Items.Count) return;
        var rect = GetItemRectangle(index);
        Invalidate(rect);
    }
}
