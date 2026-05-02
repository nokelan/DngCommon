using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

namespace DngCommon;

public enum MsgIcon    { None, Info, Success, Warning, Error }
public enum MsgButtons { OK, OKCancel, YesNo, YesNoCancel }

public class DngMessageBox : Form
{
    private readonly string     _message;
    private readonly MsgIcon    _icon;
    private readonly MsgButtons _buttons;
    private DialogResult        _dlgResult = DialogResult.OK;

    private Point _dragStart;
    private bool  _dragging;

    private static readonly Dictionary<MsgIcon, Color> _iconColors = new()
    {
        [MsgIcon.Info]    = Color.FromArgb(67,  97,  238),
        [MsgIcon.Success] = Color.FromArgb(34,  197, 94),
        [MsgIcon.Warning] = Color.FromArgb(245, 158, 11),
        [MsgIcon.Error]   = Color.FromArgb(239, 68,  68),
        [MsgIcon.None]    = Color.FromArgb(100, 116, 139),
    };

    private static readonly Dictionary<MsgIcon, string> _iconGlyph = new()
    {
        [MsgIcon.Info]    = "i",
        [MsgIcon.Success] = "✓",
        [MsgIcon.Warning] = "!",
        [MsgIcon.Error]   = "✕",
        [MsgIcon.None]    = "",
    };

    private DngMessageBox(string message, string title, MsgIcon icon, MsgButtons buttons)
    {
        _message = message;
        _icon    = icon;
        _buttons = buttons;

        FormBorderStyle = FormBorderStyle.None;
        StartPosition   = FormStartPosition.CenterParent;
        BackColor       = Color.White;
        Font            = new Font("Segoe UI", 9f);
        Size            = new Size(420, 190);

        Build(title);
        ApplyRoundedRegion();
    }

    private void Build(string title)
    {
        // ── Title bar ──────────────────────────────────────────────────
        var titleBar = new Panel { Height = 46, Dock = DockStyle.Top, BackColor = DngTheme.SurfaceAlt };
        titleBar.Paint += (_, e) =>
        {
            var g = e.Graphics;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            using var divPen    = new Pen(DngTheme.DividerColor);
            using var titleFont = new Font("Segoe UI", 10f, FontStyle.Bold);
            using var titleBrush = new SolidBrush(DngTheme.TextPrimary);
            var sf = new StringFormat { LineAlignment = StringAlignment.Center };
            g.DrawLine(divPen, 0, titleBar.Height - 1, titleBar.Width, titleBar.Height - 1);
            g.DrawString(title, titleFont, titleBrush,
                new Rectangle(16, 0, titleBar.Width - 60, titleBar.Height), sf);
        };
        titleBar.MouseDown += OnTitleMouseDown;
        titleBar.MouseMove += OnTitleMouseMove;
        titleBar.MouseUp   += (_, _) => _dragging = false;

        var btnX = new Button
        {
            Text = "✕", Size = new Size(36, 36), FlatStyle = FlatStyle.Flat,
            BackColor = Color.Transparent, ForeColor = Color.FromArgb(100, 116, 139),
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            Location = new Point(titleBar.Width - 44, 5),
            Cursor = Cursors.Hand,
        };
        btnX.FlatAppearance.BorderSize = 0;
        btnX.Click += (_, _) => { _dlgResult = DialogResult.Cancel; Close(); };
        titleBar.Controls.Add(btnX);
        titleBar.Resize += (_, _) => btnX.Location = new Point(titleBar.Width - 44, 5);
        Controls.Add(titleBar);

        // ── Button area ─────────────────────────────────────────────────
        var btnArea = new Panel { Height = 52, Dock = DockStyle.Bottom, BackColor = DngTheme.SurfaceAlt };
        btnArea.Paint += (_, e) =>
        {
            using var p = new Pen(DngTheme.DividerColor);
            e.Graphics.DrawLine(p, 0, 0, btnArea.Width, 0);
        };

        var defs = GetButtonDefs();
        int bx = btnArea.Width - 12;
        foreach (var (label, result, style) in Enumerable.Reverse(defs))
        {
            var b = new DngButton { Text = label, ColorStyle = style, Size = new Size(84, 30),
                Anchor = AnchorStyles.Top | AnchorStyles.Right };
            bx -= 88;
            b.Location = new Point(bx, 11);
            var r = result;
            b.Click += (_, _) => { _dlgResult = r; Close(); };
            btnArea.Controls.Add(b);
        }
        btnArea.Resize += (_, _) => RearrangeButtons(btnArea);
        Controls.Add(btnArea);

        // ── Body ────────────────────────────────────────────────────────
        var body = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
        body.Paint += (_, e) => PaintBody(e.Graphics, body.ClientRectangle);
        Controls.Add(body);
    }

    private void PaintBody(Graphics g, Rectangle clientRect)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        int iconSize = 40;
        int px = 20, py = clientRect.Height / 2 - iconSize / 2;
        int textX = px;

        if (_icon != MsgIcon.None)
        {
            var iconColor = _iconColors[_icon];
            var iconRect  = new Rectangle(px, py, iconSize, iconSize);
            using var path       = CirclePath(iconRect);
            using var bgBrush    = new SolidBrush(Color.FromArgb(28, iconColor));
            using var iconFont   = new Font("Segoe UI", 14f, FontStyle.Bold);
            using var iconBrush  = new SolidBrush(iconColor);
            var iconSf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.FillPath(bgBrush, path);
            g.DrawString(_iconGlyph[_icon], iconFont, iconBrush, iconRect, iconSf);
            textX = px + iconSize + 14;
        }

        var textRect = new Rectangle(textX, 0, clientRect.Width - textX - 16, clientRect.Height);
        using var textBrush = new SolidBrush(DngTheme.TextPrimary);
        var textSf = new StringFormat { LineAlignment = StringAlignment.Center, Trimming = StringTrimming.Word };
        g.DrawString(_message, Font, textBrush, textRect, textSf);
    }

    private static GraphicsPath CirclePath(Rectangle r)
    {
        var p = new GraphicsPath();
        p.AddEllipse(r);
        return p;
    }

    private static void RearrangeButtons(Panel btnArea)
    {
        int bx = btnArea.Width - 12;
        foreach (Control c in btnArea.Controls)
        {
            bx -= 88;
            c.Location = new Point(bx, 11);
        }
    }

    private void OnTitleMouseDown(object? s, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left) { _dragging = true; _dragStart = e.Location; }
    }

    private void OnTitleMouseMove(object? s, MouseEventArgs e)
    {
        if (!_dragging) return;
        var screen = PointToScreen(e.Location);
        Location = new Point(screen.X - _dragStart.X, screen.Y - _dragStart.Y);
    }

    private List<(string label, DialogResult result, ButtonStyle style)> GetButtonDefs() =>
        _buttons switch
        {
            MsgButtons.OK          => [("확인",   DialogResult.OK,     ButtonStyle.Primary)],
            MsgButtons.OKCancel    => [("확인",   DialogResult.OK,     ButtonStyle.Primary),
                                       ("취소",   DialogResult.Cancel, ButtonStyle.Ghost)],
            MsgButtons.YesNo       => [("예",     DialogResult.Yes,    ButtonStyle.Primary),
                                       ("아니오", DialogResult.No,     ButtonStyle.Ghost)],
            MsgButtons.YesNoCancel => [("예",     DialogResult.Yes,    ButtonStyle.Primary),
                                       ("아니오", DialogResult.No,     ButtonStyle.Ghost),
                                       ("취소",   DialogResult.Cancel, ButtonStyle.Ghost)],
            _ => [("확인", DialogResult.OK, ButtonStyle.Primary)],
        };

    private void ApplyRoundedRegion()
    {
        var hRgn = CreateRoundRectRgn(0, 0, Width, Height, 12, 12);
        Region = Region.FromHrgn(hRgn);
        DeleteObject(hRgn);

        Paint += (_, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var borderPen = new Pen(DngTheme.Border);
            e.Graphics.DrawRectangle(borderPen, new Rectangle(0, 0, Width - 1, Height - 1));
        };
    }

    [DllImport("gdi32.dll")] private static extern IntPtr CreateRoundRectRgn(int x1, int y1, int x2, int y2, int cx, int cy);
    [DllImport("gdi32.dll")] private static extern bool   DeleteObject(IntPtr hObject);

    // ── Static helpers ───────────────────────────────────────────────────────
    public static DialogResult Show(IWin32Window? owner, string message,
        string title = "알림", MsgIcon icon = MsgIcon.Info, MsgButtons buttons = MsgButtons.OK)
    {
        using var dlg = new DngMessageBox(message, title, icon, buttons);
        dlg.ShowDialog(owner);
        return dlg._dlgResult;
    }

    public static DialogResult Show(string message,
        string title = "알림", MsgIcon icon = MsgIcon.Info, MsgButtons buttons = MsgButtons.OK)
        => Show(null, message, title, icon, buttons);
}
