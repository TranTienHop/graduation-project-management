using System.Drawing.Drawing2D;

namespace QLDA.WinForms;

/// <summary>
/// Thống kê cho Trưởng bộ môn.
/// - Chọn một đợt: 3 khối theo giai đoạn (Đăng ký → Tiến độ → Bảo vệ) + bảng việc quá hạn + tải hướng dẫn.
/// - Tất cả đợt: thẻ tổng hợp + bảng so sánh các đợt (nhấp đúp để xem chi tiết một đợt).
/// </summary>
sealed class ThongKePage : Trang
{
    static readonly Color Xanh = Color.FromArgb(34, 139, 84);
    static readonly Color Cam = Color.FromArgb(214, 140, 20);
    static readonly Color Do = Color.FromArgb(200, 55, 45);
    static readonly Color Xam = Color.FromArgb(203, 210, 222);
    static readonly Color CamChu = Color.FromArgb(146, 88, 0);
    static readonly Color CamNen = Color.FromArgb(255, 247, 230);

    readonly TableLayoutPanel _motDot;
    readonly KhoiThongKe _khoiDk = new("ĐĂNG KÝ ĐỀ TÀI");
    readonly KhoiThongKe _khoiTd = new("TIẾN ĐỘ THỰC HIỆN");
    readonly KhoiThongKe _khoiBv = new("BẢO VỆ");
    readonly MucBang _quaHan = new("Việc quá hạn", "viec-qua-han.csv");
    readonly MucBang _taiGv = new("Tải hướng dẫn", "tai-huong-dan.csv");

    readonly TableLayoutPanel _tatCa;
    readonly FlowLayoutPanel _the = new()
    {
        Dock = DockStyle.Fill,
        WrapContents = false,
        BackColor = Mau.Nen,
        Margin = new Padding(0),
        Padding = new Padding(0, 4, 0, 0)
    };
    readonly MucBang _soSanh = new("So sánh các đợt", "thong-ke-cac-dot.csv");

    public ThongKePage()
    {
        DatTieuDe("Thống kê");

        // ----- Chế độ một đợt -----
        var khoi = BangLuoi(3);
        _khoiDk.Margin = new Padding(0, 0, 8, 16);
        _khoiTd.Margin = new Padding(8, 0, 8, 16);
        _khoiBv.Margin = new Padding(8, 0, 0, 16);
        khoi.Controls.Add(_khoiDk, 0, 0);
        khoi.Controls.Add(_khoiTd, 1, 0);
        khoi.Controls.Add(_khoiBv, 2, 0);

        var bang = BangLuoi(2, 55, 45);
        _quaHan.Margin = new Padding(0, 0, 8, 0);
        _taiGv.Margin = new Padding(8, 0, 0, 0);
        bang.Controls.Add(_quaHan, 0, 0);
        bang.Controls.Add(_taiGv, 1, 0);

        _motDot = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, BackColor = Mau.Nen, Margin = new Padding(0) };
        _motDot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        _motDot.RowStyles.Add(new RowStyle(SizeType.Absolute, 304));
        _motDot.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        _motDot.Controls.Add(khoi, 0, 0);
        _motDot.Controls.Add(bang, 0, 1);

        // ----- Chế độ tất cả đợt -----
        _tatCa = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, BackColor = Mau.Nen, Margin = new Padding(0), Visible = false };
        _tatCa.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        _tatCa.RowStyles.Add(new RowStyle(SizeType.Absolute, 132));
        _tatCa.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        _tatCa.Controls.Add(_the, 0, 0);
        _tatCa.Controls.Add(_soSanh, 0, 1);

        Than.Controls.Add(_motDot);
        Than.Controls.Add(_tatCa);

        _quaHan.Bang.CellFormatting += (s, e) =>
        {
            if (e.RowIndex < 0 || s is not DataGridView g || g.Columns[e.ColumnIndex].Name != "SoNgayTre") return;
            e.CellStyle!.ForeColor = Mau.LoiChu;
            e.CellStyle.SelectionForeColor = Mau.LoiChu;
            e.CellStyle.Font = Mau.ChuDam;
        };
        _taiGv.Bang.CellPainting += VeMucTai;
        _taiGv.Bang.CellFormatting += (s, e) =>
        {
            if (e.RowIndex < 0 || s is not DataGridView g || g.Columns[e.ColumnIndex].Name != "TinhTrang") return;
            var v = Convert.ToString(e.Value) ?? "";
            var (nen, chu) = v.StartsWith("Vượt") ? (Mau.LoiNen, Mau.LoiChu)
                : v.StartsWith("Đủ") ? (CamNen, CamChu)
                : (Mau.OnNen, Mau.OnChu);
            e.CellStyle!.BackColor = nen;
            e.CellStyle.ForeColor = chu;
            e.CellStyle.SelectionForeColor = chu;
        };
        _soSanh.Bang.CellFormatting += (s, e) =>
        {
            if (e.RowIndex < 0 || s is not DataGridView g || e.Value is not int n || n <= 0) return;
            var ten = g.Columns[e.ColumnIndex].Name;
            if (ten == "SoCongViecQuaHan") { e.CellStyle!.ForeColor = Mau.LoiChu; e.CellStyle.Font = Mau.ChuDam; }
            else if (ten == "SoDangKyCho") { e.CellStyle!.ForeColor = CamChu; e.CellStyle.Font = Mau.ChuDam; }
        };
        _soSanh.Bang.Cursor = Cursors.Hand;
        _soSanh.Bang.CellDoubleClick += (_, e) =>
        {
            if (e.RowIndex < 0 || Luoi.Dong(_soSanh.Bang) is not { } r) return;
            CuaSo.NapLaiDot?.Invoke(r.Chuoi("MaDot"));
            Tai();
        };
    }

    static TableLayoutPanel BangLuoi(int soCot, params float[] tiLe)
    {
        var t = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = soCot, RowCount = 1, BackColor = Mau.Nen, Margin = new Padding(0) };
        for (var i = 0; i < soCot; i++)
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, tiLe.Length > i ? tiLe[i] : 100f / soCot));
        t.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        return t;
    }

    public override void Tai()
    {
        var dot = BoLoc.HienTai;
        Chay(() =>
        {
            var t = Phien.Goi.ThongKe(dot.Ma);
            var mot = dot.Ma is not null && t.Rows.Count == 1;
            if (mot) HienMotDot(t.Rows[0]);
            else HienTatCa(t);
            _motDot.Visible = mot;
            _tatCa.Visible = !mot;
        });
    }

    // ===================== Một đợt =====================

    void HienMotDot(DataRow r)
    {
        var ma = r.Chuoi("MaDot");
        DatTieuDe("Thống kê", $"{r.Chuoi("TenDot")}  ·  {r.Chuoi("TrangThaiDot")}");

        int sv = r.So("SoSinhVienHieuLuc"), cho = r.So("SoDangKyCho"), duyet = r.So("SoDangKyDaDuyet"),
            tuChoi = r.So("SoDangKyTuChoi"), dong = r.So("SoDangKyDong"),
            quaHan = r.So("SoCongViecQuaHan"), choNx = r.So("SoBaoCaoChoNhanXet"),
            buoi = r.So("SoBuoiBaoVe"), dat = r.So("SoDat"), khongDat = r.So("SoKhongDat"),
            daCham = r.So("SoDaCham"), datTam = r.So("SoDatTamTinh");
        var phanTram = r.Le("PhanTramHoanThanh");
        var diemTb = r.Le("DiemTrungBinh");
        var congBo = r.Bit("DaCongBo");

        // --- Đăng ký ---
        var dongDk = new List<KhoiThongKe.Dong>
        {
            cho > 0
                ? new($"{cho} đăng ký đang chờ duyệt", CamChu, true)
                : new("Không còn đăng ký chờ duyệt", Mau.OnChu)
        };
        if (tuChoi > 0) dongDk.Add(new($"{tuChoi} bị từ chối / yêu cầu sửa", Mau.LoiChu));
        if (dong > 0) dongDk.Add(new($"{dong} đăng ký đã đóng (đổi đề tài, rút)", Mau.Phu));
        _khoiDk.Dat(sv.ToString(), "SV có đăng ký hiệu lực",
            [new("đã duyệt", duyet, Xanh), new("chờ duyệt", cho, Cam)],
            [.. dongDk],
            vach: cho > 0 ? Cam : Xanh,
            lien: "Duyệt đăng ký  →", moLien: () => CuaSo.MoTrang?.Invoke("dk"));

        // --- Tiến độ ---
        if (duyet == 0)
        {
            _khoiTd.Dat("—", "chưa có đăng ký được duyệt", [],
                [new("Tiến độ hiển thị khi có sinh viên được duyệt đề tài.", Mau.Phu)], vach: Xam);
        }
        else
        {
            var p = (int)Math.Round(phanTram ?? 0);
            _khoiTd.Dat($"{p}%", "hoàn thành trung bình",
                [new("hoàn thành", p, Mau.Navy)],
                [
                    quaHan > 0 ? new($"{quaHan} công việc quá hạn", Mau.LoiChu, true) : new("Không có công việc quá hạn", Mau.OnChu),
                    choNx > 0 ? new($"{choNx} báo cáo chờ GVHD nhận xét", CamChu) : new("Báo cáo đã nhận xét hết", Mau.Phu)
                ],
                tong: 100, chuGiai: false, vach: quaHan > 0 ? Do : Xanh);
        }

        // --- Bảo vệ ---
        var dongBv = new List<KhoiThongKe.Dong>();
        KhoiThongKe.Doan[] doanBv;
        if (buoi == 0)
        {
            doanBv = [];
            dongBv.Add(new("Chưa xếp lịch bảo vệ cho sinh viên nào", Mau.Phu));
        }
        else if (congBo)
        {
            doanBv = [new("đạt", dat, Xanh), new("không đạt", khongDat, Do), new("chưa có KQ", buoi - dat - khongDat, Xam)];
            dongBv.Add(new($"Tỉ lệ đạt {TiLe(dat, buoi)}", Mau.Chu, true));
        }
        else
        {
            doanBv = [new("đạt", datTam, Xanh), new("dưới 5,0", daCham - datTam, Do), new("chưa chấm", buoi - daCham, Xam)];
            dongBv.Add(daCham > 0
                ? new($"Đạt (tạm tính) {TiLe(datTam, daCham)}", Mau.Chu, true)
                : new("Chưa có phiếu chấm", Mau.Phu));
        }
        if (diemTb is not null) dongBv.Add(new($"Điểm trung bình {diemTb:0.0}", Mau.Chu));
        if (!congBo && buoi > daCham) dongBv.Add(new($"{buoi - daCham} buổi chưa có phiếu chấm", CamChu));
        _khoiBv.Dat(duyet > 0 ? $"{buoi}/{duyet}" : buoi.ToString(), "SV đã có lịch bảo vệ",
            doanBv, [.. dongBv],
            tong: buoi,
            nhan: congBo ? new("Đã công bố", Mau.OnNen, Mau.OnChu) : new("Chưa công bố", CamNen, CamChu),
            lien: congBo ? "Hội đồng và lịch  →" : "Công bố kết quả  →",
            moLien: () => CuaSo.MoTrang?.Invoke(congBo ? "hd" : "cb"));

        // --- Bảng việc quá hạn ---
        var qh = Phien.Goi.ViecQuaHan(ma);
        _quaHan.DatTieuDe(qh.Rows.Count > 0 ? $"Việc quá hạn ({qh.Rows.Count})" : "Việc quá hạn");
        _quaHan.Gan(qh, "Không có công việc nào quá hạn.",
            new Cot("HoTenSV", "Sinh viên", 160),
            new Cot("TenCongViec", "Công việc", 160, true),
            new Cot("HanNopBaoCao", "Hạn nộp", 110),
            new Cot("SoNgayTre", "Trễ (ngày)", 100));

        // --- Bảng tải hướng dẫn ---
        var tai = TaoBangTai(Phien.Goi.TaiHuongDan(ma, null));
        _taiGv.DatTieuDe(tai.Rows.Count > 0 ? $"Tải hướng dẫn ({tai.Rows.Count} GV)" : "Tải hướng dẫn");
        _taiGv.Gan(tai, "Chưa có giảng viên nào có đề tài trong đợt.",
            new Cot("HoTen", "Giảng viên", 140, true),
            new Cot("MucTai", "SV / hạn mức", 190),
            new Cot("TinhTrang", "Tình trạng", 120));
    }

    static string TiLe(int a, int b) => b == 0 ? "—" : $"{a}/{b} · {Math.Round(100.0 * a / b)}%";

    static DataTable TaoBangTai(DataTable goc)
    {
        var t = new DataTable();
        t.Columns.Add("HoTen", typeof(string));
        t.Columns.Add("MucTai", typeof(string));
        t.Columns.Add("TinhTrang", typeof(string));
        t.Columns.Add("TiLe", typeof(double));
        var ds = goc.Rows.Cast<DataRow>()
            .Where(x => x.So("SoSinhVienHuongDan") > 0 || x.So("SoDeTai") > 0)
            .Select(x =>
            {
                int n = x.So("SoSinhVienHuongDan"), h = x.So("HanMucHuongDan");
                var tiLe = h == 0 ? (n > 0 ? 2.0 : 0) : (double)n / h;
                var tt = n > h ? $"Vượt {n - h}" : n == h ? "Đủ hạn mức" : $"Còn {h - n} chỗ";
                return (Ten: x.Chuoi("HoTen"), Muc: $"{n} / {h}", tt, tiLe);
            })
            .OrderByDescending(x => x.tiLe).ThenBy(x => x.Ten);
        foreach (var x in ds) t.Rows.Add(x.Ten, x.Muc, x.tt, x.tiLe);
        return t;
    }

    void VeMucTai(object? s, DataGridViewCellPaintingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0 || s is not DataGridView g || g.Columns[e.ColumnIndex].Name != "MucTai") return;
        if (g.Rows[e.RowIndex].DataBoundItem is not DataRowView v || e.Graphics is null) return;
        e.Paint(e.ClipBounds, DataGridViewPaintParts.All & ~DataGridViewPaintParts.ContentForeground);
        var tiLe = Convert.ToDouble(v["TiLe"]);
        var chu = Convert.ToString(v["MucTai"]) ?? "";
        var b = e.CellBounds;
        const int rongChu = 56;
        var thanh = new Rectangle(b.X + 10, b.Y + b.Height / 2 - 4, Math.Max(24, b.Width - 28 - rongChu), 8);
        using (var nen = new SolidBrush(Color.FromArgb(236, 239, 245))) e.Graphics.FillRectangle(nen, thanh);
        var mau = tiLe > 1 ? Do : tiLe >= 1 ? Cam : Xanh;
        using (var br = new SolidBrush(mau))
            e.Graphics.FillRectangle(br, thanh.X, thanh.Y, (int)(thanh.Width * Math.Min(1, tiLe)), thanh.Height);
        TextRenderer.DrawText(e.Graphics, chu, g.DefaultCellStyle.Font ?? g.Font,
            new Rectangle(thanh.Right + 8, b.Y, rongChu + 8, b.Height), Mau.Chu,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        e.Handled = true;
    }

    // ===================== Tất cả đợt =====================

    void HienTatCa(DataTable t)
    {
        DatTieuDe("Thống kê", "Tổng hợp tất cả các đợt. Nhấp đúp một đợt trong bảng để xem chi tiết.");
        var ds = t.Rows.Cast<DataRow>().ToList();
        int Tong(string c) => ds.Sum(r => r.So(c));
        var cho = Tong("SoDangKyCho");
        var quaHan = Tong("SoCongViecQuaHan");
        var dangMo = ds.Count(r => r.Chuoi("TrangThaiDot") == "Đang mở");
        var daCb = ds.Where(r => r.Bit("DaCongBo")).ToList();
        int datCb = daCb.Sum(r => r.So("SoDat")), buoiCb = daCb.Sum(r => r.So("SoBuoiBaoVe"));

        _the.SuspendLayout();
        _the.Controls.Clear();
        _the.Controls.Add(Kit.TheSo("Số đợt", dangMo > 0 ? $"{ds.Count}  ·  {dangMo} đang mở" : ds.Count.ToString()));
        _the.Controls.Add(Kit.TheSo("Đăng ký chờ duyệt", cho.ToString(), cho > 0 ? Cam : Xanh, cho > 0 ? CamChu : null));
        _the.Controls.Add(Kit.TheSo("Việc quá hạn", quaHan.ToString(), quaHan > 0 ? Do : Xanh, quaHan > 0 ? Mau.LoiChu : null));
        _the.Controls.Add(Kit.TheSo("Sinh viên đã bảo vệ", Tong("SoBuoiBaoVe").ToString(), Mau.Navy));
        _the.Controls.Add(Kit.TheSo("Tỉ lệ đạt (đợt đã công bố)", buoiCb == 0 ? "—" : $"{Math.Round(100.0 * datCb / buoiCb)}%", Mau.Navy));
        _the.ResumeLayout();

        t.Columns.Add("KetQuaDat", typeof(string));
        t.Columns.Add("CongBo", typeof(string));
        foreach (var r in ds)
        {
            var cb = r.Bit("DaCongBo");
            r["KetQuaDat"] = cb
                ? $"{r.So("SoDat")}/{r.So("SoBuoiBaoVe")}"
                : r.So("SoDaCham") > 0 ? $"{r.So("SoDatTamTinh")}/{r.So("SoDaCham")} (tạm)" : "—";
            r["CongBo"] = cb ? "Đã công bố" : "Chưa công bố";
        }
        _soSanh.Gan(t, "Chưa có đợt đồ án nào.",
            new Cot("TenDot", "Đợt", 240),
            new Cot("TrangThaiDot", "Trạng thái", 110),
            new Cot("SoSinhVienHieuLuc", "SV có ĐK", 100),
            new Cot("SoDangKyCho", "Chờ duyệt", 100),
            new Cot("SoCongViecQuaHan", "Quá hạn", 90),
            new Cot("SoBuoiBaoVe", "Bảo vệ", 80),
            new Cot("KetQuaDat", "Đạt", 110),
            new Cot("DiemTrungBinh", "Điểm TB", 90),
            new Cot("CongBo", "Kết quả", 130));
    }
}

/// <summary>Khối số liệu một giai đoạn: tiêu đề, số chính, thanh tỉ lệ, chú giải, các dòng ghi chú và liên kết.</summary>
sealed class KhoiThongKe : Panel
{
    public readonly record struct Doan(string Ten, int GiaTri, Color Mau);
    public readonly record struct Dong(string Chu, Color Mau, bool Dam = false);
    public readonly record struct Nhan(string Chu, Color Nen, Color MauChu);

    static readonly Font FTieuDe = new("Segoe UI", 9f, FontStyle.Bold);
    static readonly Font FSo = new("Segoe UI", 22f, FontStyle.Bold);
    static readonly Color NenThanh = Color.FromArgb(236, 239, 245);
    const TextFormatFlags Trai = TextFormatFlags.Left | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine;
    const int Le = 20;

    readonly string _tieuDe;
    readonly LinkLabel _lien;
    string _so = "—", _chuThich = "";
    Doan[] _doan = [];
    Dong[] _dong = [];
    int _tong;
    bool _chuGiai = true;
    Color _vach = Mau.Navy;
    Nhan? _nhan;
    Action? _moLien;

    public KhoiThongKe(string tieuDe)
    {
        _tieuDe = tieuDe;
        Dock = DockStyle.Fill;
        BackColor = Mau.Trang;
        DoubleBuffered = true;
        ResizeRedraw = true;
        _lien = new LinkLabel
        {
            AutoSize = true,
            Font = Mau.ChuDam,
            LinkColor = Mau.NavyNhat,
            ActiveLinkColor = Mau.Navy,
            LinkBehavior = LinkBehavior.HoverUnderline,
            BackColor = Mau.Trang,
            Visible = false
        };
        _lien.LinkClicked += (_, _) => _moLien?.Invoke();
        Controls.Add(_lien);
        Resize += (_, _) => DatViTriLien();
    }

    void DatViTriLien() => _lien.Location = new Point(Le - 2, ClientSize.Height - _lien.Height - 14);

    public void Dat(string so, string chuThich, Doan[] doan, Dong[] dong, int tong = 0, bool chuGiai = true,
                    Color? vach = null, Nhan? nhan = null, string? lien = null, Action? moLien = null)
    {
        _so = so;
        _chuThich = chuThich;
        _doan = doan;
        _dong = dong;
        _tong = tong;
        _chuGiai = chuGiai;
        _vach = vach ?? Mau.Navy;
        _nhan = nhan;
        _moLien = moLien;
        _lien.Text = lien ?? "";
        _lien.Visible = lien is not null;
        DatViTriLien();
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        var w = ClientSize.Width;
        using (var vien = new Pen(Mau.Vien)) g.DrawRectangle(vien, 0, 0, w - 1, ClientSize.Height - 1);
        using (var vach = new SolidBrush(_vach)) g.FillRectangle(vach, 0, 0, w, 4);
        g.SmoothingMode = SmoothingMode.AntiAlias;

        // Tiêu đề + nhãn trạng thái bên phải
        var phai = w - Le;
        if (_nhan is { } n)
        {
            var sz = TextRenderer.MeasureText(g, n.Chu, FTieuDe, Size.Empty, TextFormatFlags.NoPadding);
            var r = new Rectangle(phai - sz.Width - 16, 14, sz.Width + 16, sz.Height + 8);
            using (var p = BoGoc(r, r.Height / 2))
            using (var b = new SolidBrush(n.Nen))
                g.FillPath(b, p);
            TextRenderer.DrawText(g, n.Chu, FTieuDe, r, n.MauChu,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            phai = r.Left - 8;
        }
        TextRenderer.DrawText(g, _tieuDe, FTieuDe, new Rectangle(Le, 18, Math.Max(10, phai - Le), 20), Mau.Phu, Trai);

        // Số chính + chú thích
        var szSo = TextRenderer.MeasureText(g, _so, FSo, Size.Empty, TextFormatFlags.NoPadding);
        TextRenderer.DrawText(g, _so, FSo, new Point(Le, 44), Mau.Chu, TextFormatFlags.NoPadding);
        var xCap = Le + szSo.Width + 10;
        var hCap = TextRenderer.MeasureText(g, "Ag", Mau.ChuNho, Size.Empty, TextFormatFlags.NoPadding).Height;
        TextRenderer.DrawText(g, _chuThich, Mau.ChuNho,
            new Rectangle(xCap, 44 + szSo.Height - hCap - 6, Math.Max(10, w - Le - xCap), hCap + 2), Mau.Phu, Trai);

        // Thanh tỉ lệ
        var y = 44 + szSo.Height + 12;
        var thanh = new Rectangle(Le, y, w - 2 * Le, 10);
        using (var p = BoGoc(thanh, 5))
        {
            using (var b = new SolidBrush(NenThanh)) g.FillPath(b, p);
            var mau = Math.Max(_tong, _doan.Sum(d => Math.Max(0, d.GiaTri)));
            if (mau > 0)
            {
                var cu = g.Save();
                g.SetClip(p);
                float x = thanh.Left;
                foreach (var d in _doan)
                {
                    if (d.GiaTri <= 0) continue;
                    var rong = thanh.Width * d.GiaTri / (float)mau;
                    using var b = new SolidBrush(d.Mau);
                    g.FillRectangle(b, x, thanh.Top, rong, thanh.Height);
                    x += rong;
                }
                g.Restore(cu);
            }
        }
        y = thanh.Bottom + 10;

        // Chú giải
        if (_chuGiai && _doan.Length > 0)
        {
            var x = Le;
            const int hDong = 20;
            foreach (var d in _doan)
            {
                var chu = $"{d.GiaTri} {d.Ten}";
                var sz = TextRenderer.MeasureText(g, chu, Mau.ChuNho, Size.Empty, TextFormatFlags.NoPadding);
                var can = 12 + sz.Width;
                if (x > Le && x + can > w - Le) { x = Le; y += hDong; }
                using (var b = new SolidBrush(d.Mau)) g.FillEllipse(b, x, y + (sz.Height - 8) / 2f, 8, 8);
                TextRenderer.DrawText(g, chu, Mau.ChuNho, new Point(x + 12, y), Mau.Phu, TextFormatFlags.NoPadding);
                x += can + 16;
            }
            y += hDong + 6;
        }
        else y += 4;

        // Các dòng ghi chú
        foreach (var d in _dong)
        {
            TextRenderer.DrawText(g, d.Chu, d.Dam ? Mau.ChuDam : Mau.ChuThuong,
                new Rectangle(Le, y, w - 2 * Le, 22), d.Mau, Trai | TextFormatFlags.VerticalCenter);
            y += 24;
        }
    }

    static GraphicsPath BoGoc(Rectangle r, int banKinh)
    {
        var d = Math.Min(banKinh * 2, Math.Min(r.Width, r.Height));
        var p = new GraphicsPath();
        if (d <= 0) { p.AddRectangle(r); return p; }
        p.AddArc(r.X, r.Y, d, d, 180, 90);
        p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        p.CloseFigure();
        return p;
    }
}

/// <summary>Một mục bảng có tiêu đề, liên kết Xuất CSV và trạng thái rỗng.</summary>
sealed class MucBang : Panel
{
    readonly Label _tieuDe;
    readonly Label _trong;
    readonly string _tenTep;
    public DataGridView Bang { get; } = Luoi.Tao();

    public MucBang(string tieuDe, string tenTep)
    {
        _tenTep = tenTep;
        Dock = DockStyle.Fill;
        BackColor = Mau.Nen;

        var dau = new Panel { Dock = DockStyle.Top, Height = 38, BackColor = Mau.Nen };
        _tieuDe = new Label
        {
            Dock = DockStyle.Fill,
            Text = tieuDe,
            Font = Mau.ChuMuc,
            ForeColor = Mau.Chu,
            TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true
        };
        var xuat = new LinkLabel
        {
            Dock = DockStyle.Right,
            AutoSize = true,
            Text = "Xuất CSV",
            Font = Mau.ChuNho,
            LinkColor = Mau.NavyNhat,
            ActiveLinkColor = Mau.Navy,
            LinkBehavior = LinkBehavior.HoverUnderline,
            Padding = new Padding(0, 11, 0, 0)
        };
        xuat.LinkClicked += (_, _) => Luoi.XuatCsv(FindForm()!, Bang, _tenTep);
        dau.Controls.Add(_tieuDe);
        dau.Controls.Add(xuat);

        var than = new Panel { Dock = DockStyle.Fill, BackColor = Mau.Trang, Padding = new Padding(1) };
        than.Paint += (_, e) =>
        {
            using var pen = new Pen(Mau.Vien);
            e.Graphics.DrawRectangle(pen, 0, 0, than.Width - 1, than.Height - 1);
        };
        _trong = new Label
        {
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Mau.Phu,
            BackColor = Mau.Trang,
            Visible = false
        };
        than.Controls.Add(Bang);
        than.Controls.Add(_trong);

        Controls.Add(than);
        Controls.Add(dau);
    }

    public void DatTieuDe(string tieuDe) => _tieuDe.Text = tieuDe;

    public void Gan(DataTable bang, string khiTrong, params Cot[] cot)
    {
        Luoi.Gan(Bang, bang, cot);
        // Luoi.Gan tắt cuộn ngang khi có cột giãn; ở đây bảng nằm trong nửa màn hình nên cần cuộn ngang khi cửa sổ hẹp.
        Bang.ScrollBars = ScrollBars.Both;
        var co = bang.Rows.Count > 0;
        _trong.Text = khiTrong;
        _trong.Visible = !co;
        Bang.Visible = co;
    }
}
