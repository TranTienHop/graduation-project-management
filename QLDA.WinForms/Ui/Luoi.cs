using System.Reflection;
using System.Text;

namespace QLDA.WinForms.Ui;

readonly record struct Cot(string Truong, string TieuDe, int Rong = 140, bool Gian = false, bool BocDong = false);

static class Luoi
{
    static readonly HashSet<string> TrangThai = new(StringComparer.Ordinal)
    {
        "Chờ", "Đã duyệt", "Từ chối", "Yêu cầu chỉnh sửa", "Đã đóng",
        "Mở", "Đóng", "Đề xuất", "Chuẩn bị", "Đang mở", "Đã đóng",
        "Chưa làm", "Đang làm", "Hoàn thành", "Đúng hạn", "Muộn", "Không hợp lệ",
        "Đạt", "Không đạt", "Chưa bảo vệ", "Hoạt động", "Khóa",
        "Quá hạn", "Nộp muộn", "Chưa công bố", "Đã công bố"
    };

    public static DataGridView Tao()
    {
        var g = new DataGridView
        {
            Dock = DockStyle.Fill,
            BackgroundColor = Mau.Trang,
            BorderStyle = BorderStyle.None,
            CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
            GridColor = Mau.Vien,
            RowHeadersVisible = false,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            AutoGenerateColumns = true,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None,
            EnableHeadersVisualStyles = false,
            ColumnHeadersHeight = 48,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
            RowTemplate = { Height = 38 },
            Font = Mau.ChuThuong,
            ScrollBars = ScrollBars.Both
        };
        g.ColumnHeadersDefaultCellStyle.BackColor = Mau.Navy;
        g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        g.ColumnHeadersDefaultCellStyle.Font = Mau.ChuDam;
        g.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        g.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
        g.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 4, 10, 4);
        g.DefaultCellStyle.BackColor = Mau.Trang;
        g.DefaultCellStyle.ForeColor = Mau.Chu;
        g.DefaultCellStyle.SelectionBackColor = Mau.Chon;
        g.DefaultCellStyle.SelectionForeColor = Mau.Chu;
        g.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        g.DefaultCellStyle.Padding = new Padding(10, 2, 10, 2);
        g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 252);
        g.AlternatingRowsDefaultCellStyle.SelectionBackColor = Mau.Chon;
        typeof(DataGridView).InvokeMember("DoubleBuffered",
            BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.SetProperty,
            null, g, [true]);
        g.CellFormatting += DinhDang;
        return g;
    }

    public static void Gan(DataGridView g, DataTable? bang, params Cot[] cot)
    {
        g.SuspendLayout();
        try
        {
            g.DataSource = null;
            g.AutoGenerateColumns = false;
            g.Columns.Clear();

            if (bang is null)
            {
                g.RowTemplate.Height = 38;
                g.DataSource = new DataTable();
                return;
            }

            var fontTieu = g.ColumnHeadersDefaultCellStyle.Font ?? g.Font;
            var fontO = g.DefaultCellStyle.Font ?? g.Font;
            var padO = g.DefaultCellStyle.Padding.Horizontal + 12;
            var padTieu = g.ColumnHeadersDefaultCellStyle.Padding.Horizontal + 28;
            var caoChu = TextRenderer.MeasureText("Ag", fontO).Height;
            var coBoc = false;
            var coGian = false;

            foreach (var dinh in cot)
            {
                if (string.IsNullOrEmpty(dinh.Truong) || !bang.Columns.Contains(dinh.Truong))
                    continue;

                var doRongTieu = TextRenderer.MeasureText(dinh.TieuDe, fontTieu).Width + padTieu;
                var doRongNoi = 0;
                foreach (DataRow row in bang.Rows)
                {
                    var s = row[dinh.Truong]?.ToString();
                    if (string.IsNullOrEmpty(s)) continue;
                    var w = TextRenderer.MeasureText(s, fontO).Width;
                    if (w > doRongNoi) doRongNoi = w;
                }

                int rong;
                if (dinh.BocDong && dinh.Gian)
                {
                    // Cột tên Fill + 2 dòng: chiếm phần còn lại, không tạo thanh cuộn ngang.
                    rong = Math.Max(dinh.Rong, doRongTieu);
                    coBoc = true;
                    coGian = true;
                }
                else if (dinh.BocDong)
                {
                    rong = Math.Max(dinh.Rong, Math.Max(doRongTieu, doRongNoi * 6 / 10 + padO));
                    coBoc = true;
                }
                else
                {
                    rong = Math.Max(Math.Max(dinh.Rong, 60), Math.Max(doRongTieu, doRongNoi + padO));
                }

                if (dinh.Gian) coGian = true;

                var cotMoi = new DataGridViewTextBoxColumn
                {
                    Name = dinh.Truong,
                    DataPropertyName = dinh.Truong,
                    HeaderText = dinh.TieuDe,
                    ReadOnly = true,
                    SortMode = DataGridViewColumnSortMode.Automatic,
                    Resizable = DataGridViewTriState.True,
                    AutoSizeMode = dinh.Gian
                        ? DataGridViewAutoSizeColumnMode.Fill
                        : DataGridViewAutoSizeColumnMode.None,
                    Width = rong,
                    FillWeight = Math.Max(rong, 100),
                    MinimumWidth = dinh.Gian ? Math.Max(doRongTieu, 120) : Math.Max(doRongTieu, 60)
                };
                if (dinh.BocDong)
                {
                    cotMoi.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                    cotMoi.DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopLeft;
                }
                g.Columns.Add(cotMoi);
            }

            var caoDong = coBoc
                ? caoChu * 2 + g.DefaultCellStyle.Padding.Vertical + 10
                : 38;
            g.RowTemplate.Height = caoDong;
            g.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            g.ScrollBars = coGian ? ScrollBars.Vertical : ScrollBars.Both;
            g.DataSource = bang.DefaultView;
            if (coBoc)
            {
                foreach (DataGridViewRow r in g.Rows)
                    r.Height = caoDong;
            }
        }
        finally
        {
            g.ResumeLayout();
        }
    }

    public static void Loc(DataGridView g, string tuKhoa)
    {
        if (g.DataSource is not DataView dv || dv.Table is null) return;
        var q = tuKhoa.Trim();
        if (q.Length == 0)
        {
            dv.RowFilter = "";
            return;
        }
        q = q.Replace("'", "''").Replace("[", "[[]").Replace("%", "[%]").Replace("*", "[*]");
        var phan = new List<string>();
        foreach (DataColumn c in dv.Table.Columns)
        {
            var ten = c.ColumnName.Replace("]", "]]");
            phan.Add($"Convert([{ten}], 'System.String') LIKE '%{q}%'");
        }
        try { dv.RowFilter = string.Join(" OR ", phan); }
        catch { dv.RowFilter = ""; }
    }

    public static DataRow? Dong(DataGridView g)
    {
        if (g.CurrentRow?.DataBoundItem is not DataRowView v) return null;
        return v.Row;
    }

    public static void XuatCsv(IWin32Window chu, DataGridView g, string tenGoiY)
    {
        if (g.Rows.Count == 0)
        {
            MessageBox.Show(chu, "Không có dòng nào để xuất.", "Xuất danh sách", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        using var dlg = new SaveFileDialog
        {
            Filter = "CSV (*.csv)|*.csv",
            FileName = tenGoiY,
            Title = "Xuất danh sách"
        };
        if (dlg.ShowDialog(chu) != DialogResult.OK) return;
        var cot = g.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible).OrderBy(c => c.DisplayIndex).ToList();
        var sb = new StringBuilder();
        sb.AppendLine(string.Join(",", cot.Select(c => Csv(c.HeaderText))));
        foreach (DataGridViewRow row in g.Rows)
        {
            if (row.IsNewRow) continue;
            sb.AppendLine(string.Join(",", cot.Select(c => Csv(Convert.ToString(row.Cells[c.Index].FormattedValue)))));
        }
        File.WriteAllText(dlg.FileName, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
    }

    static string Csv(string? s)
    {
        s ??= "";
        if (s.Contains('"') || s.Contains(',') || s.Contains('\n') || s.Contains('\r'))
            return "\"" + s.Replace("\"", "\"\"") + "\"";
        return s;
    }

    static void DinhDang(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (sender is not DataGridView g || e.RowIndex < 0 || e.Value is null || e.Value == DBNull.Value) return;
        switch (e.Value)
        {
            case DateTime dt:
            {
                var tenCot = g.Columns[e.ColumnIndex].Name;
                // Cột ngày nghiệp vụ (gửi, sinh, mở/đóng đợt...) chỉ hiện ngày; cột nộp/chấm vẫn giữ giờ nếu có.
                var chiNgay = tenCot is "NgayGui" or "NgayDoc" or "NgaySinh" or "NgayMoDK" or "NgayDongDK"
                    or "HanNopSanPham" or "NgayBatDauBaoVe" or "NgayBaoVe" or "NgayBatDau" or "NgayKetThuc"
                    or "HanNopBaoCao" or "NgayDuyet" or "NgayXacNhan" or "NgayTao"
                    || dt.TimeOfDay == TimeSpan.Zero;
                e.Value = chiNgay ? dt.ToString("dd/MM/yyyy") : dt.ToString("dd/MM/yyyy HH:mm");
                e.FormattingApplied = true;
                break;
            }
            case TimeSpan ts:
                e.Value = ts.ToString(@"hh\:mm");
                e.FormattingApplied = true;
                break;
            case decimal d:
                e.Value = d.ToString("0.0");
                e.FormattingApplied = true;
                break;
            case bool b:
                e.Value = b ? "Có" : "Không";
                e.FormattingApplied = true;
                break;
        }

        var chuoi = Convert.ToString(e.Value) ?? "";
        if (!TrangThai.Contains(chuoi)) return;
        var (nen, chu) = MauTrangThai(chuoi);
        e.CellStyle.BackColor = nen;
        e.CellStyle.ForeColor = chu;
        e.CellStyle.SelectionForeColor = chu;
    }

    static (Color Nen, Color Chu) MauTrangThai(string s) => s switch
    {
        "Đã duyệt" or "Đạt" or "Hoàn thành" or "Đúng hạn" or "Hoạt động" or "Đang mở" or "Mở" or "Đã công bố" =>
            (Color.FromArgb(232, 245, 233), Color.FromArgb(20, 108, 67)),
        "Từ chối" or "Không đạt" or "Không hợp lệ" or "Khóa" or "Quá hạn" or "Nộp muộn" =>
            (Color.FromArgb(253, 236, 234), Color.FromArgb(159, 29, 29)),
        "Yêu cầu chỉnh sửa" or "Muộn" or "Đang làm" or "Chờ" =>
            (Color.FromArgb(255, 247, 230), Color.FromArgb(146, 88, 0)),
        _ => (Color.FromArgb(241, 243, 246), Color.FromArgb(71, 85, 105))
    };
}

enum KieuNut { Chinh, Phu, Nguy }

static class Kit
{
    public static Button Nut(string text, KieuNut kieu)
    {
        var b = new Button
        {
            Text = text,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            MinimumSize = new Size(88, 40),
            Padding = new Padding(12, 8, 12, 8),
            FlatStyle = FlatStyle.Flat,
            Font = Mau.ChuDam,
            TextAlign = ContentAlignment.MiddleCenter,
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false,
            UseCompatibleTextRendering = true
        };
        b.FlatAppearance.BorderSize = kieu == KieuNut.Chinh ? 0 : 1;
        switch (kieu)
        {
            case KieuNut.Chinh:
                b.BackColor = Mau.Navy;
                b.ForeColor = Color.White;
                b.FlatAppearance.MouseOverBackColor = Mau.NavyNhat;
                break;
            case KieuNut.Nguy:
                b.BackColor = Mau.Trang;
                b.ForeColor = Mau.LoiChu;
                b.FlatAppearance.BorderColor = Color.FromArgb(244, 184, 180);
                b.FlatAppearance.MouseOverBackColor = Mau.LoiNen;
                break;
            default:
                b.BackColor = Mau.Trang;
                b.ForeColor = Mau.Chu;
                b.FlatAppearance.BorderColor = Mau.Vien;
                b.FlatAppearance.MouseOverBackColor = Mau.Nen;
                break;
        }
        return b;
    }

    public static TextBox OTim(string goiY)
    {
        var t = new TextBox
        {
            Font = Mau.ChuThuong,
            BorderStyle = BorderStyle.FixedSingle,
            Width = 280,
            PlaceholderText = goiY
        };
        return t;
    }

    public static Panel TheSo(string tieuDe, string giaTri, Color? vach = null, Color? mauSo = null)
    {
        var mauVach = vach ?? Mau.Vang;
        var dai = giaTri.Length > 28;
        var card = new Panel
        {
            Width = dai ? 320 : 240,
            Height = 108,
            Margin = new Padding(0, 0, 16, 16),
            BackColor = Mau.Trang
        };
        card.Paint += (_, e) =>
        {
            var r = card.ClientRectangle;
            r.Width -= 1;
            r.Height -= 1;
            using var pen = new Pen(Mau.Vien);
            e.Graphics.DrawRectangle(pen, r);
            using var gold = new SolidBrush(mauVach);
            e.Graphics.FillRectangle(gold, 0, 0, card.Width, 4);
        };
        card.Controls.Add(new Label
        {
            Text = tieuDe,
            ForeColor = Mau.Phu,
            Font = Mau.ChuNho,
            AutoSize = false,
            Location = new Point(16, 16),
            Size = new Size(card.Width - 32, 32)
        });
        card.Controls.Add(new Label
        {
            Text = giaTri,
            ForeColor = mauSo ?? Mau.Chu,
            Font = dai ? Mau.ChuDam : Mau.ChuSo,
            AutoEllipsis = true,
            AutoSize = false,
            Location = new Point(16, 52),
            Size = new Size(card.Width - 32, 40)
        });
        return card;
    }
}

sealed class NutBam : UserControl
{
    public Button Nut { get; }
    readonly ToolTip _tip = new() { ShowAlways = true };

    public NutBam(string text, KieuNut kieu)
    {
        Margin = new Padding(0, 0, 8, 8);
        Nut = Kit.Nut(text, kieu);
        Nut.Location = Point.Empty;
        var co = Nut.PreferredSize;
        Size = new Size(Math.Max(co.Width + 8, 96), Math.Max(co.Height, 42));
        Nut.Size = Size;
        Controls.Add(Nut);
    }

    public void Dat(bool bat, string? lyDo)
    {
        Nut.Enabled = bat;
        var chu = lyDo ?? "";
        _tip.SetToolTip(this, chu);
        _tip.SetToolTip(Nut, chu);
    }
}
