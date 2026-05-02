using System.ComponentModel;

namespace DngCommon;

[ToolboxItem(true)]
public class DngDatePicker : Panel
{
    private readonly DateTimePicker _inner;
    private bool _focused;

    private static readonly Color _back = Color.White;

    public DateTime Value
    {
        get => _inner.Value;
        set => _inner.Value = value;
    }

    public string CustomFormat
    {
        get => _inner.CustomFormat ?? "yyyy-MM-dd";
        set { _inner.CustomFormat = value; _inner.Format = DateTimePickerFormat.Custom; }
    }

    public event EventHandler? ValueChanged;

    public DngDatePicker()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer, true);
        Size      = new Size(160, 28);
        BackColor = _back;
        Cursor    = Cursors.Default;

        _inner = new DateTimePicker
        {
            CustomFormat              = "yyyy-MM-dd",
            Format                    = DateTimePickerFormat.Custom,
            CalendarTitleBackColor    = DngTheme.Accent,
            CalendarTitleForeColor    = Color.White,
            CalendarMonthBackground   = Color.White,
            CalendarForeColor         = DngTheme.TextPrimary,
            CalendarTrailingForeColor = Color.FromArgb(180, 190, 210),
            Font                      = new Font("Segoe UI", 9f),
        };
        _inner.GotFocus     += (_, _) => { _focused = true;  Invalidate(); };
        _inner.LostFocus    += (_, _) => { _focused = false; Invalidate(); };
        _inner.ValueChanged += (s, e) => ValueChanged?.Invoke(s, e);

        Controls.Add(_inner);
        Resize += (_, _) => LayoutInner();
        LayoutInner();
    }

    private void LayoutInner()
    {
        int py = Math.Max(0, (Height - _inner.PreferredHeight) / 2);
        _inner.SetBounds(4, py, Width - 8, _inner.PreferredHeight);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(_back);
        using var pen = new Pen(_focused ? DngTheme.Accent : DngTheme.Border, _focused ? 2f : 1f);
        DrawRoundedBorder(g, pen, new Rectangle(0, 0, Width - 1, Height - 1), 6);
    }

    private static void DrawRoundedBorder(Graphics g, Pen pen, Rectangle r, int rad)
    {
        int d = rad * 2;
        g.DrawArc(pen, r.X,          r.Y,          d, d, 180, 90);
        g.DrawLine(pen, r.X + rad,   r.Y,          r.Right - rad, r.Y);
        g.DrawArc(pen, r.Right - d,  r.Y,          d, d, 270, 90);
        g.DrawLine(pen, r.Right,     r.Y + rad,    r.Right, r.Bottom - rad);
        g.DrawArc(pen, r.Right - d,  r.Bottom - d, d, d, 0, 90);
        g.DrawLine(pen, r.Right - rad, r.Bottom,   r.X + rad, r.Bottom);
        g.DrawArc(pen, r.X,          r.Bottom - d, d, d, 90, 90);
        g.DrawLine(pen, r.X,         r.Bottom - rad, r.X, r.Y + rad);
    }
}
