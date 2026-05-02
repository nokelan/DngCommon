using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace DngCommon;

public class SideNavItem
{
    public string Key         { get; set; } = "";
    public string Icon        { get; set; } = "";
    public string Label       { get; set; } = "";
    public bool   IsSeparator { get; set; }
}

[ToolboxItem(true)]
public class DngSideNavPanel : Panel
{
    private readonly List<SideNavItem> _items = new();
    private string _selectedKey   = "";
    private string _headerTitle   = "메뉴";
    private bool   _collapsed;
    private Color  _accentColor   = DngTheme.Accent;

    // 캐시된 폰트
    private readonly Font _fontHeader     = new("Segoe UI", 11f, FontStyle.Bold);
    private readonly Font _fontHeaderCollapsed = new("Segoe UI", 14f, FontStyle.Bold);
    private readonly Font _fontIcon       = new("Segoe UI", 11f);
    private readonly Font _fontLabel      = new("Segoe UI", 9f);

    private const int ITEM_H      = 40;
    private const int HEADER_H    = 56;
    private const int EXPANDED_W  = 220;
    private const int COLLAPSED_W = 52;

    public event EventHandler<string>? ItemSelected;

    [Category("DNG Common")]
    public string HeaderTitle
    {
        get => _headerTitle;
        set { _headerTitle = value; Invalidate(); }
    }

    [Category("DNG Common")]
    [DefaultValue(false)]
    public bool Collapsed
    {
        get => _collapsed;
        set { _collapsed = value; Width = _collapsed ? COLLAPSED_W : EXPANDED_W; Invalidate(); }
    }

    [Category("DNG Common")]
    public string SelectedKey
    {
        get => _selectedKey;
        set { _selectedKey = value; Invalidate(); }
    }

    [Category("DNG Common")]
    public Color AccentColor
    {
        get => _accentColor;
        set { _accentColor = value; Invalidate(); }
    }

    [Browsable(false)]
    public IReadOnlyList<SideNavItem> Items => _items.AsReadOnly();

    public DngSideNavPanel()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer, true);
        BackColor = Color.FromArgb(30, 41, 59);
        Width     = EXPANDED_W;
        Cursor    = Cursors.Hand;
    }

    public void AddItem(string key, string icon, string label)
    {
        _items.Add(new SideNavItem { Key = key, Icon = icon, Label = label });
        Invalidate();
    }

    public void AddSeparator()
    {
        _items.Add(new SideNavItem { IsSeparator = true });
        Invalidate();
    }

    public void ClearItems()
    {
        _items.Clear();
        _selectedKey = "";
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode     = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        using var bgBrush = new SolidBrush(Color.FromArgb(30, 41, 59));
        g.FillRectangle(bgBrush, ClientRectangle);

        // Header
        var hdr = new Rectangle(0, 0, Width, HEADER_H);
        using var hdrBrush = new SolidBrush(Color.FromArgb(22, 30, 46));
        g.FillRectangle(hdrBrush, hdr);
        using var hdrLine = new Pen(Color.FromArgb(50, 65, 90));
        g.DrawLine(hdrLine, 0, HEADER_H - 1, Width, HEADER_H - 1);

        var hdrSf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        g.DrawString(_collapsed ? "≡" : _headerTitle,
            _collapsed ? _fontHeaderCollapsed : _fontHeader,
            Brushes.White,
            new RectangleF(_collapsed ? 0 : 16, 0, _collapsed ? Width : Width - 32, HEADER_H),
            _collapsed ? hdrSf : new StringFormat { LineAlignment = StringAlignment.Center });

        // Items
        int y = HEADER_H + 6;
        var textColor   = Color.FromArgb(148, 163, 184);
        var iconSf      = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        var labelSf     = new StringFormat { LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter };

        foreach (var item in _items)
        {
            if (item.IsSeparator)
            {
                using var sepPen = new Pen(Color.FromArgb(50, 65, 90));
                g.DrawLine(sepPen, 12, y + 8, Width - 12, y + 8);
                y += 20;
                continue;
            }

            bool selected = item.Key == _selectedKey;
            var  itemRect = new Rectangle(6, y, Width - 12, ITEM_H - 4);

            if (selected)
            {
                using var path = RoundedRect(itemRect, 6);
                using var selBrush = new SolidBrush(Color.FromArgb(55, _accentColor.R, _accentColor.G, _accentColor.B));
                g.FillPath(selBrush, path);
                using var accentBarBrush = new SolidBrush(_accentColor);
                g.FillRectangle(accentBarBrush, new Rectangle(6, y + 3, 3, ITEM_H - 10));
            }

            var iconRect = new Rectangle(itemRect.X, itemRect.Y, 38, itemRect.Height);
            using var iconBrush = new SolidBrush(selected ? Color.White : textColor);
            g.DrawString(item.Icon, _fontIcon, iconBrush, iconRect, iconSf);

            if (!_collapsed)
            {
                var labelRect = new Rectangle(itemRect.X + 42, itemRect.Y, itemRect.Width - 46, itemRect.Height);
                using var labelBrush = new SolidBrush(selected ? Color.White : textColor);
                g.DrawString(item.Label, _fontLabel, labelBrush, labelRect, labelSf);
            }

            y += ITEM_H;
        }
    }

    protected override void OnMouseClick(MouseEventArgs e)
    {
        base.OnMouseClick(e);
        if (e.Y < HEADER_H) return;

        int y = HEADER_H + 6;
        foreach (var item in _items)
        {
            if (item.IsSeparator) { y += 20; continue; }
            var itemRect = new Rectangle(6, y, Width - 12, ITEM_H - 4);
            if (itemRect.Contains(e.Location))
            {
                _selectedKey = item.Key;
                Invalidate();
                ItemSelected?.Invoke(this, item.Key);
                return;
            }
            y += ITEM_H;
        }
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

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _fontHeader.Dispose();
            _fontHeaderCollapsed.Dispose();
            _fontIcon.Dispose();
            _fontLabel.Dispose();
        }
        base.Dispose(disposing);
    }
}
