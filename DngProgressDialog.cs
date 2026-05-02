using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

namespace DngCommon;

public class DngProgressDialog : Form
{
    private readonly Label          _msgLabel;
    private readonly DngProgressBar _bar;
    private DngButton?              _btnCancel;
    private bool                    _cancelRequested;
    private System.Windows.Forms.Timer? _indeterTimer;

    public bool CancelRequested => _cancelRequested;
    public event EventHandler?  CancelClicked;

    private Point _dragStart;
    private bool  _dragging;

    private DngProgressDialog(string title, string message, bool indeterminate, bool canCancel)
    {
        FormBorderStyle = FormBorderStyle.None;
        StartPosition   = FormStartPosition.CenterParent;
        BackColor       = Color.White;
        Font            = new Font("Segoe UI", 9f);
        Size            = new Size(420, canCancel ? 170 : 140);

        var titleBar = new Panel { Height = 44, Dock = DockStyle.Top, BackColor = DngTheme.SurfaceAlt };
        titleBar.Paint += (_, e) =>
        {
            var g = e.Graphics;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            using var divPen     = new Pen(DngTheme.DividerColor);
            using var titleFont  = new Font("Segoe UI", 10f, FontStyle.Bold);
            using var titleBrush = new SolidBrush(DngTheme.TextPrimary);
            var sf = new StringFormat { LineAlignment = StringAlignment.Center };
            g.DrawLine(divPen, 0, titleBar.Height - 1, titleBar.Width, titleBar.Height - 1);
            g.DrawString(title, titleFont, titleBrush,
                new Rectangle(16, 0, titleBar.Width - 20, titleBar.Height), sf);
        };
        titleBar.MouseDown += (_, e) => { if (e.Button == MouseButtons.Left) { _dragging = true; _dragStart = e.Location; } };
        titleBar.MouseMove += (_, e) => { if (!_dragging) return; var s = PointToScreen(e.Location); Location = new Point(s.X - _dragStart.X, s.Y - _dragStart.Y); };
        titleBar.MouseUp   += (_, _) => _dragging = false;
        Controls.Add(titleBar);

        if (canCancel)
        {
            var btnArea = new Panel { Height = 50, Dock = DockStyle.Bottom, BackColor = DngTheme.SurfaceAlt };
            btnArea.Paint += (_, e) =>
            {
                using var p = new Pen(DngTheme.DividerColor);
                e.Graphics.DrawLine(p, 0, 0, btnArea.Width, 0);
            };
            _btnCancel = new DngButton { Text = "취소", ColorStyle = ButtonStyle.Ghost, Size = new Size(84, 28), Anchor = AnchorStyles.Top | AnchorStyles.Right };
            _btnCancel.Location = new Point(Width - 96, 11);
            _btnCancel.Click += (_, _) =>
            {
                _cancelRequested   = true;
                _btnCancel.Enabled = false;
                _btnCancel.Text    = "취소 중...";
                CancelClicked?.Invoke(this, EventArgs.Empty);
            };
            btnArea.Controls.Add(_btnCancel);
            btnArea.Resize += (_, _) => { if (_btnCancel != null) _btnCancel.Location = new Point(btnArea.Width - 96, 11); };
            Controls.Add(btnArea);
        }

        var body = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(20, 14, 20, 14) };

        _msgLabel = new Label
        {
            Text      = message,
            AutoSize  = false,
            Dock      = DockStyle.Top,
            Height    = 26,
            ForeColor = DngTheme.TextPrimary,
            Font      = new Font("Segoe UI", 9f),
            TextAlign = ContentAlignment.MiddleLeft
        };

        _bar = new DngProgressBar
        {
            Dock       = DockStyle.Top,
            Height     = 22,
            ColorStyle = ButtonStyle.Primary,
            ShowText   = !indeterminate
        };

        body.Controls.Add(_bar);
        body.Controls.Add(_msgLabel);
        Controls.Add(body);

        if (indeterminate) StartIndeterminateAnimation();
        ApplyRoundedRegion();
    }

    private void StartIndeterminateAnimation()
    {
        _indeterTimer = new System.Windows.Forms.Timer { Interval = 25 };
        int step = 0;
        _indeterTimer.Tick += (_, _) =>
        {
            step = (step + 2) % 101;
            _bar.Value = step;
        };
        _indeterTimer.Start();
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _indeterTimer?.Stop();
        _indeterTimer?.Dispose();
        base.OnFormClosed(e);
    }

    public void UpdateProgress(int value, string? message = null)
    {
        if (IsDisposed) return;
        if (InvokeRequired) { Invoke(() => UpdateProgress(value, message)); return; }
        _bar.Value = value;
        if (message != null) _msgLabel.Text = message;
    }

    public void Complete(string message = "완료")
    {
        if (IsDisposed) return;
        if (InvokeRequired) { Invoke(() => Complete(message)); return; }
        _indeterTimer?.Stop();
        _bar.Value      = 100;
        _bar.ColorStyle = ButtonStyle.Success;
        _bar.ShowText   = true;
        _msgLabel.Text  = message;
    }

    public void CloseDialog()
    {
        if (IsDisposed) return;
        if (InvokeRequired) { Invoke(CloseDialog); return; }
        Close();
    }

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

    public static DngProgressDialog Create(string title, string message = "처리 중...", bool canCancel = false)
        => new(title, message, false, canCancel);

    public static DngProgressDialog CreateIndeterminate(string title, string message = "처리 중...", bool canCancel = false)
        => new(title, message, true, canCancel);
}
