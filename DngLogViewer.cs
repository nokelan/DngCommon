using System.ComponentModel;

namespace DngCommon;

public enum LogLevel { Info, Success, Warning, Error, Debug }

[ToolboxItem(true)]
public class DngLogViewer : UserControl
{
    private readonly RichTextBox _rtb;
    private readonly TextBox     _filterBox;
    private readonly List<(string text, LogLevel level, DateTime time)> _allLines = new();
    private const int MaxLines = 5000;
    private bool _autoScroll    = true;
    private bool _showTimestamp = true;

    private static readonly Dictionary<LogLevel, Color> _levelColors = new()
    {
        [LogLevel.Info]    = Color.FromArgb(30,  41,  59),
        [LogLevel.Success] = Color.FromArgb(22,  163, 74),
        [LogLevel.Warning] = Color.FromArgb(202, 138, 4),
        [LogLevel.Error]   = Color.FromArgb(220, 38,  38),
        [LogLevel.Debug]   = Color.FromArgb(100, 116, 139),
    };

    [Category("DNG Common")]
    [DefaultValue(true)]
    public bool AutoScroll
    {
        get => _autoScroll;
        set => _autoScroll = value;
    }

    [Category("DNG Common")]
    [DefaultValue(true)]
    public bool ShowTimestamp
    {
        get => _showTimestamp;
        set { _showTimestamp = value; RebuildView(); }
    }

    public DngLogViewer()
    {
        BackColor   = Color.White;
        BorderStyle = BorderStyle.FixedSingle;

        var toolbar = new Panel
        {
            Height    = 36,
            Dock      = DockStyle.Top,
            BackColor = Color.FromArgb(248, 249, 252),
            Padding   = new Padding(6, 6, 6, 5)
        };
        toolbar.Paint += (_, e) =>
        {
            using var pen = new Pen(Color.FromArgb(220, 222, 235));
            e.Graphics.DrawLine(pen, 0, toolbar.Height - 1, toolbar.Width, toolbar.Height - 1);
        };

        _filterBox = new TextBox
        {
            PlaceholderText = "필터...",
            Width           = 140,
            BorderStyle     = BorderStyle.FixedSingle,
            Font            = new Font("Segoe UI", 8.5f),
            Dock            = DockStyle.Left,
        };
        _filterBox.TextChanged += (_, _) => RebuildView();

        var btnClear = new DngButton { Text = "지우기", ColorStyle = ButtonStyle.Ghost, Size = new Size(60, 24), Dock = DockStyle.Right, Font = new Font("Segoe UI", 8f) };
        btnClear.Click += (_, _) => ClearLog();

        var btnCopy = new DngButton { Text = "복사", ColorStyle = ButtonStyle.Ghost, Size = new Size(52, 24), Dock = DockStyle.Right, Font = new Font("Segoe UI", 8f) };
        btnCopy.Click += (_, _) => CopyToClipboard();

        toolbar.Controls.Add(_filterBox);
        toolbar.Controls.Add(btnCopy);
        toolbar.Controls.Add(btnClear);

        _rtb = new RichTextBox
        {
            Dock        = DockStyle.Fill,
            ReadOnly    = true,
            BackColor   = Color.FromArgb(252, 253, 254),
            ForeColor   = Color.FromArgb(30, 41, 59),
            Font        = new Font("Consolas", 8.5f),
            BorderStyle = BorderStyle.None,
            ScrollBars  = RichTextBoxScrollBars.Vertical,
        };

        Controls.Add(_rtb);
        Controls.Add(toolbar);
    }

    public void AppendLine(string text, LogLevel level = LogLevel.Info)
    {
        if (InvokeRequired) { Invoke(() => AppendLine(text, level)); return; }
        var entry = (text, level, DateTime.Now);
        _allLines.Add(entry);
        if (_allLines.Count > MaxLines)
        {
            _allLines.RemoveRange(0, _allLines.Count - MaxLines);
            RebuildView();
            return;
        }
        WriteToRtb(entry, _filterBox.Text.Trim());
    }

    private void WriteToRtb((string text, LogLevel level, DateTime time) entry, string filter)
    {
        string display = _showTimestamp ? $"[{entry.time:HH:mm:ss}] {entry.text}" : entry.text;
        if (!string.IsNullOrEmpty(filter) && !display.Contains(filter, StringComparison.OrdinalIgnoreCase)) return;

        _rtb.SelectionStart  = _rtb.TextLength;
        _rtb.SelectionLength = 0;
        _rtb.SelectionColor  = _levelColors[entry.level];
        _rtb.AppendText(display + Environment.NewLine);

        if (_autoScroll)
        {
            _rtb.SelectionStart = _rtb.Text.Length;
            _rtb.ScrollToCaret();
        }
    }

    private void RebuildView()
    {
        _rtb.Clear();
        string filter = _filterBox.Text.Trim();
        foreach (var entry in _allLines)
            WriteToRtb(entry, filter);
    }

    public void ClearLog()
    {
        _allLines.Clear();
        _rtb.Clear();
    }

    private void CopyToClipboard()
    {
        if (_rtb.Text.Length > 0) Clipboard.SetText(_rtb.Text);
    }

    public string GetAllText() => string.Join(Environment.NewLine,
        _allLines.Select(l => _showTimestamp ? $"[{l.time:HH:mm:ss}] {l.text}" : l.text));
}
