using System.ComponentModel;

namespace DngCommon;

[ToolboxItem(true)]
public class DngTextBox : Panel
{
    private readonly TextBox _inner;
    private bool _focused;
    private string _placeholder = "";

    [Category("DNG Common")]
    [Description("Placeholder 텍스트")]
    public string PlaceholderText
    {
        get => _placeholder;
        set { _placeholder = value; _inner.Invalidate(); Invalidate(); }
    }

    [Browsable(true)]
    public new string Text
    {
        get => _inner.Text;
        set => _inner.Text = value ?? "";
    }

    [Browsable(true)]
    public bool Multiline
    {
        get => _inner.Multiline;
        set
        {
            _inner.Multiline = value;
            _inner.ScrollBars = value ? ScrollBars.Vertical : ScrollBars.None;
            AdjustInner();
        }
    }

    public new Font Font
    {
        get => _inner.Font;
        set { _inner.Font = value; }
    }

    public DngTextBox()
    {
        _inner = new TextBox
        {
            BorderStyle = BorderStyle.None,
            Font = new Font("Segoe UI", 9f),
            BackColor = Color.White,
        };
        Padding = new Padding(4, 3, 4, 3);
        BackColor = Color.White;
        Size = new Size(160, 24);

        Controls.Add(_inner);
        AdjustInner();

        _inner.GotFocus  += (_, _) => { _focused = true;  Invalidate(); };
        _inner.LostFocus += (_, _) => { _focused = false; Invalidate(); };
        _inner.TextChanged += (_, _) => Invalidate();
    }

    private void AdjustInner()
    {
        _inner.Location = new Point(Padding.Left, Padding.Top);
        _inner.Width = Width - Padding.Left - Padding.Right;
        if (!_inner.Multiline)
            _inner.Height = _inner.PreferredHeight;
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        AdjustInner();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;

        using var backBrush = new SolidBrush(Color.White);
        g.FillRectangle(backBrush, ClientRectangle);

        if (string.IsNullOrEmpty(_inner.Text) && !string.IsNullOrEmpty(_placeholder) && !_focused)
        {
            var sf = new StringFormat { LineAlignment = StringAlignment.Center };
            var phRect = new RectangleF(_inner.Left, _inner.Top, _inner.Width, _inner.Height > 0 ? _inner.Height : Height - 6);
            using var phBrush = new SolidBrush(DngTheme.TextSecondary);
            g.DrawString(_placeholder, _inner.Font, phBrush, phRect, sf);
        }

        var borderColor = _focused ? DngTheme.Accent : DngTheme.Border;
        float borderWidth = _focused ? 2f : 1f;
        using var pen = new Pen(borderColor, borderWidth);
        var borderRect = new Rectangle(0, 0, Width - 1, Height - 1);
        g.DrawRectangle(pen, borderRect);
    }

    protected override void OnClick(EventArgs e)
    {
        base.OnClick(e);
        _inner.Focus();
    }
}
