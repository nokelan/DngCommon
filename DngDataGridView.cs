using System.ComponentModel;
using System.Drawing.Drawing2D;
using ClosedXML.Excel;

namespace DngCommon;

[ToolboxItem(true)]
public class DngDataGridView : DataGridView
{
    private bool _showRowNumbers = true;
    private int  _sortColumnIndex   = -1;
    private SortOrder _sortOrder    = SortOrder.None;
    private int  _hoverColumnIndex  = -1;

    private readonly Font _rowNumFont = new("Segoe UI", 8f);

    [Category("DNG Common")]
    [Description("왼쪽에 행 번호 표시 (Excel 스타일)")]
    public bool ShowRowNumbers
    {
        get => _showRowNumbers;
        set { _showRowNumbers = value; RowHeadersVisible = value; ApplyStyle(); }
    }

    public DngDataGridView()
    {
        SetStyle(ControlStyles.OptimizedDoubleBuffer, true);

        BorderStyle                  = BorderStyle.None;
        CellBorderStyle              = DataGridViewCellBorderStyle.SingleHorizontal;
        ColumnHeadersBorderStyle     = DataGridViewHeaderBorderStyle.None;
        EnableHeadersVisualStyles    = false;
        AllowUserToAddRows           = false;
        AllowUserToResizeRows        = false;
        SelectionMode                = DataGridViewSelectionMode.FullRowSelect;
        BackgroundColor              = DngTheme.Surface;
        Font                         = new Font("Segoe UI", 9f);
        GridColor                    = DngTheme.GridLine;

        ApplyStyle();

        CellPainting          += OnHeaderCellPainting;
        ColumnHeaderMouseClick += OnColumnHeaderClicked;
        MouseMove              += OnMouseMoveOverHeader;
        MouseLeave             += (_, _) => { _hoverColumnIndex = -1; InvalidateColumnHeaders(); };
    }

    private void ApplyStyle()
    {
        ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor         = DngTheme.GridHeaderBack,
            ForeColor         = DngTheme.GridHeaderFore,
            Font              = new Font("Segoe UI", 9f, FontStyle.Bold),
            SelectionBackColor = DngTheme.GridHeaderBack,
            SelectionForeColor = DngTheme.GridHeaderFore,
            Padding           = new Padding(6, 0, 0, 0),
            Alignment         = DataGridViewContentAlignment.MiddleLeft,
        };
        ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
        ColumnHeadersHeight = 28;

        RowHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor          = DngTheme.GridRowHeader,
            ForeColor          = DngTheme.TextSecondary,
            Font               = new Font("Segoe UI", 8f),
            SelectionBackColor = DngTheme.GridSelectBack,
            SelectionForeColor = DngTheme.GridSelectFore,
            Alignment          = DataGridViewContentAlignment.MiddleRight,
            Padding            = new Padding(0, 0, 4, 0),
        };
        RowHeadersVisible            = _showRowNumbers;
        RowHeadersWidth              = 44;
        RowHeadersWidthSizeMode      = DataGridViewRowHeadersWidthSizeMode.DisableResizing;

        DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor          = DngTheme.Surface,
            ForeColor          = DngTheme.TextPrimary,
            SelectionBackColor = DngTheme.GridSelectBack,
            SelectionForeColor = DngTheme.GridSelectFore,
            Padding            = new Padding(4, 0, 0, 0),
            Font               = new Font("Segoe UI", 9f),
        };

        AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor          = DngTheme.GridRowAlt,
            SelectionBackColor = DngTheme.GridSelectBack,
            SelectionForeColor = DngTheme.GridSelectFore,
        };

        GridColor = DngTheme.GridLine;
    }

    // ─── 헤더 커스텀 그리기 ───────────────────────────────────────────────
    private void OnHeaderCellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
    {
        if (e.RowIndex != -1 || e.Graphics == null) return;

        var g    = e.Graphics;
        var rect = e.CellBounds;
        g.SmoothingMode = SmoothingMode.None;

        bool isHover = (e.ColumnIndex == _hoverColumnIndex);
        var  backColor = isHover ? DngTheme.GridHeaderHover : DngTheme.GridHeaderBack;
        using var headerBrush = new SolidBrush(backColor);
        g.FillRectangle(headerBrush, rect);

        // 하단 구분선 (진하게)
        using var botPen = new Pen(DngTheme.GridHeaderBorder, 1f);
        g.DrawLine(botPen, rect.Left, rect.Bottom - 1, rect.Right, rect.Bottom - 1);

        // 컬럼 우측 구분선
        using var sepPen = new Pen(DngTheme.GridHeaderBorder, 1f);
        g.DrawLine(sepPen, rect.Right - 1, rect.Top + 4, rect.Right - 1, rect.Bottom - 5);

        if (e.Value != null)
        {
            int arrowW = (e.ColumnIndex == _sortColumnIndex && _sortOrder != SortOrder.None) ? 16 : 0;
            var sf       = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter };
            var textRect = new RectangleF(rect.X + 6, rect.Y, rect.Width - 10 - arrowW, rect.Height);
            using var textBrush = new SolidBrush(DngTheme.GridHeaderFore);
            g.DrawString(e.Value.ToString() ?? "", ColumnHeadersDefaultCellStyle.Font ?? Font, textBrush, textRect, sf);
        }

        // 정렬 화살표
        if (e.ColumnIndex == _sortColumnIndex && _sortOrder != SortOrder.None)
        {
            int ax = rect.Right - 16;
            int ay = rect.Top + rect.Height / 2;
            DrawSortArrow(g, ax, ay, _sortOrder == SortOrder.Ascending);
        }

        e.Handled = true;
    }

    private static void DrawSortArrow(Graphics g, int cx, int cy, bool ascending)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using var brush = new SolidBrush(DngTheme.Accent);
        const int w = 7, h = 4;
        Point[] pts = ascending
            ? [new(cx - w/2, cy + h/2), new(cx + w/2, cy + h/2), new(cx, cy - h/2)]
            : [new(cx - w/2, cy - h/2), new(cx + w/2, cy - h/2), new(cx, cy + h/2)];
        g.FillPolygon(brush, pts);
    }

    // ─── 컬럼 헤더 클릭 → 정렬 ───────────────────────────────────────────
    private void OnColumnHeaderClicked(object? sender, DataGridViewCellMouseEventArgs e)
    {
        if (e.ColumnIndex < 0) return;
        var col = Columns[e.ColumnIndex];
        if (col.SortMode == DataGridViewColumnSortMode.NotSortable) return;

        if (_sortColumnIndex == e.ColumnIndex)
        {
            _sortOrder = _sortOrder == SortOrder.Ascending ? SortOrder.Descending : SortOrder.Ascending;
        }
        else
        {
            _sortColumnIndex = e.ColumnIndex;
            _sortOrder       = SortOrder.Ascending;
        }

        Sort(col, _sortOrder == SortOrder.Ascending
            ? System.ComponentModel.ListSortDirection.Ascending
            : System.ComponentModel.ListSortDirection.Descending);

        InvalidateColumnHeaders();
    }

    // ─── 헤더 hover 추적 ─────────────────────────────────────────────────
    private void OnMouseMoveOverHeader(object? sender, MouseEventArgs e)
    {
        var hit = HitTest(e.X, e.Y);
        int newHover = (hit.Type == DataGridViewHitTestType.ColumnHeader) ? hit.ColumnIndex : -1;
        if (newHover == _hoverColumnIndex) return;
        _hoverColumnIndex = newHover;
        InvalidateColumnHeaders();
    }

    private void InvalidateColumnHeaders()
    {
        if (ColumnCount == 0) return;
        Invalidate(new Rectangle(0, 0, Width, ColumnHeadersHeight));
    }

    // ─── 행 번호 ─────────────────────────────────────────────────────────
    protected override void OnRowPostPaint(DataGridViewRowPostPaintEventArgs e)
    {
        base.OnRowPostPaint(e);
        if (!_showRowNumbers) return;

        string rowNum = (e.RowIndex + 1).ToString();
        var rect = new Rectangle(e.RowBounds.Left, e.RowBounds.Top, RowHeadersWidth - 4, e.RowBounds.Height);
        using var brush = new SolidBrush(DngTheme.TextSecondary);
        var sf = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center };
        e.Graphics.DrawString(rowNum, _rowNumFont, brush, rect, sf);
    }

    // ─── 외곽 테두리 ─────────────────────────────────────────────────────
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        using var pen = new Pen(DngTheme.Border, 1f);
        e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _rowNumFont.Dispose();
        base.Dispose(disposing);
    }

    // ─── Excel 내보내기 ───────────────────────────────────────────────────
    public void ExportToExcel(string? filePath = null, string sheetName = "Sheet1")
    {
        if (string.IsNullOrEmpty(filePath))
        {
            using var dlg = new SaveFileDialog
            {
                Title      = "Excel로 저장",
                Filter     = "Excel 파일 (*.xlsx)|*.xlsx",
                DefaultExt = "xlsx",
                FileName   = "export.xlsx",
            };
            if (dlg.ShowDialog() != DialogResult.OK) return;
            filePath = dlg.FileName;
        }

        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add(sheetName);
        var hc = DngTheme.GridHeaderBack;

        int col = 1;
        foreach (DataGridViewColumn column in Columns)
        {
            if (!column.Visible) continue;
            var cell = ws.Cell(1, col);
            cell.Value                        = column.HeaderText;
            cell.Style.Font.Bold              = true;
            cell.Style.Fill.BackgroundColor   = XLColor.FromArgb(hc.R, hc.G, hc.B);
            cell.Style.Alignment.Horizontal   = XLAlignmentHorizontalValues.Center;
            col++;
        }

        int row = 2;
        foreach (DataGridViewRow dgvRow in Rows)
        {
            col = 1;
            foreach (DataGridViewColumn column in Columns)
            {
                if (!column.Visible) continue;
                var value = dgvRow.Cells[column.Index].Value;
                var cell  = ws.Cell(row, col);

                if      (value is long l)       cell.Value = l;
                else if (value is int i)         cell.Value = i;
                else if (value is double d)      cell.Value = d;
                else if (value is decimal m)     cell.Value = (double)m;
                else if (value is DateTime dt)   { cell.Value = dt; cell.Style.DateFormat.Format = "yyyy-MM-dd"; }
                else                             cell.Value = value?.ToString() ?? "";
                col++;
            }
            row++;
        }

        ws.ColumnsUsed().AdjustToContents();
        ws.SheetView.FreezeRows(1);

        var range = ws.Range(1, 1, row - 1, col - 1);
        range.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        range.Style.Border.InsideBorder  = XLBorderStyleValues.Hair;

        wb.SaveAs(filePath);
    }
}
