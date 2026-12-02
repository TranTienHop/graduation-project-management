namespace QLDA.WinForms;

sealed class DeTaiSinhVienPage : Trang
{
    readonly FlowLayoutPanel _chip = new()
    {
        Dock = DockStyle.Top,
        Height = 36,
        WrapContents = false,
        BackColor = Mau.Trang,
        Padding = new Padding(12, 8, 12, 0)
    };
    readonly Label _tomTat = new()
    {
        Dock = DockStyle.Fill,
        AutoSize = false,
        ForeColor = Mau.Chu,
        Font = Mau.ChuThuong,
        TextAlign = ContentAlignment.TopLeft,
        Padding = new Padding(12, 4, 12, 8)
    };
    readonly Panel _the;
    readonly TextBox _tim;
    readonly DataGridView _deTai = Luoi.Tao();
    readonly DataGridView _lichSu = Luoi.Tao();
    NutBam _dk = null!;
    NutBam _deXuat = null!;
    NutBam _dong = null!;
    string? _maDk;
    string _tt = "";

    public DeTaiSinhVienPage()
    {
        DatTieuDe("Đề tài và đăng ký", "Chọn đề tài đang mở, hoặc tự đề xuất. Mỗi đợt chỉ có một đăng ký đang chờ hoặc đã duyệt.");
        _dk = ThemNut("Đăng ký đề tài này", DangKy, KieuNut.Chinh);
        _deXuat = ThemNut("Tự đề xuất", DeXuat);
        _dong = ThemNut("Đóng đăng ký", DongDangKy, KieuNut.Nguy);
        ThemNut("Xem mô tả", XemMoTa);
        ThemNut("Xuất CSV", () => Luoi.XuatCsv(FindForm()!, _deTai, "de-tai.csv"));

        _the = new Panel { Dock = DockStyle.Top, Height = 96, BackColor = Mau.Trang, Margin = new Padding(0), Padding = new Padding(4, 0, 0, 0) };
        _the.Paint += (_, e) =>
        {
            var r = _the.ClientRectangle; r.Width -= 1; r.Height -= 1;
            using var pen = new Pen(Mau.Vien);
            e.Graphics.DrawRectangle(pen, r);
            using var g = new SolidBrush(Mau.Vang);
            e.Graphics.FillRectangle(g, 0, 0, 4, _the.Height);
        };
        // Fill trước, Top sau — Dock: control thêm sau nằm trên trong thứ tự z, nhưng Top chiếm mép trước.
        _the.Controls.Add(_tomTat);
        _the.Controls.Add(_chip);

        var bang = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, BackColor = Mau.Nen };
        bang.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
        bang.RowStyles.Add(new RowStyle(SizeType.Percent, 58));
        bang.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
        bang.RowStyles.Add(new RowStyle(SizeType.Percent, 42));
        _tim = Kit.OTim("Tìm đề tài, giảng viên...");
        _tim.Dock = DockStyle.Left;
        _tim.TextChanged += (_, _) => Luoi.Loc(_deTai, _tim.Text);
        _deTai.SelectionChanged += (_, _) => CapNhatNut();
        _deTai.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) XemMoTa(); };
        var t1 = new Label { Text = "Đề tài trong đợt", Font = Mau.ChuDam, Dock = DockStyle.Fill, TextAlign = ContentAlignment.BottomLeft };
        var t2 = new Label { Text = "Lịch sử đăng ký của tôi", Font = Mau.ChuDam, Dock = DockStyle.Fill, TextAlign = ContentAlignment.BottomLeft };
        bang.Controls.Add(t1, 0, 0);
        bang.Controls.Add(Vien(_deTai), 0, 1);
        bang.Controls.Add(t2, 0, 2);
        bang.Controls.Add(Vien(_lichSu), 0, 3);

        var goc = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 12, 0, 0), BackColor = Mau.Nen };
        goc.Controls.Add(bang);
        var timWrap = new Panel { Dock = DockStyle.Top, Height = 36, BackColor = Mau.Nen };
        _tim.Location = new Point(0, 2);
        timWrap.Controls.Add(_tim);
        Than.Controls.Add(goc);
        Than.Controls.Add(timWrap);
        Than.Controls.Add(_the);
    }

    static Panel Vien(Control c)
    {
        var p = new Panel { Dock = DockStyle.Fill, BackColor = Mau.Trang, Padding = new Padding(1), Margin = new Padding(0, 4, 0, 4) };
        c.Dock = DockStyle.Fill;
        p.Controls.Add(c);
        return p;
    }

    public override void Tai()
    {
        var sv = Phien.Toi.MaSinhVien!;
        var dot = BoLoc.HienTai.Ma;
        Chay(() =>
        {
            var hien = Phien.Goi.DangKyHienTai(sv, dot);
            _maDk = null;
            _tt = "";
            if (hien is not null)
            {
                var r = hien.Rows[0];
                _maDk = r.Chuoi("MaDangKy");
                _tt = r.Chuoi("TrangThaiDuyet");
                VeChip(_tt);
                var ly = r.Chuoi("LyDoTuChoi");
                _tomTat.Text = $"{r.Chuoi("TenDeTai")}  ·  {r.Chuoi("TenGVHD")}  ·  {r.Chuoi("TenDot")}"
                    + (ly.Length > 0 ? "\n" + ly : "\n" + GoiY(_tt));
            }
            else
            {
                VeChip(null);
                _tomTat.Text = "Chưa có đăng ký trong đợt đang chọn.\n" + GoiY("");
            }

            Luoi.Gan(_deTai, Phien.Goi.DeTai(dot, null),
                new Cot("MaDeTai", "Mã", 90),
                new Cot("TenDeTai", "Tên đề tài", 380, Gian: true, BocDong: true),
                new Cot("LoaiDeTai", "Loại", 110),
                new Cot("TenGiangVien", "GVHD", 160),
                new Cot("NguonDeXuat", "Nguồn", 110),
                new Cot("TrangThai", "Trạng thái", 110),
                new Cot("HoTenSVDangKy", "Sinh viên giữ", 160),
                new Cot("TrangThaiDangKy", "Đăng ký", 120));
            Luoi.Gan(_lichSu, Phien.Goi.DangKy(dot, sv, null, null),
                new Cot("LanDangKy", "Lần", 50),
                new Cot("NgayDangKy", "Ngày", 140),
                new Cot("TenDeTai", "Đề tài", 380, Gian: true, BocDong: true),
                new Cot("TenGVHD", "GVHD", 150),
                new Cot("TrangThaiDuyet", "Trạng thái", 150),
                new Cot("LyDoTuChoi", "Ghi chú", 200));
            if (_tim.TextLength > 0) Luoi.Loc(_deTai, _tim.Text);
        });
        CapNhatNut();
    }

    static string GoiY(string tt) => tt switch
    {
        "Chờ" => "Đăng ký đang chờ. Bạn chưa gửi thêm được.",
        "Đã duyệt" => "Có thể báo cáo tiến độ và nộp sản phẩm. Muốn đổi đề tài thì đóng đăng ký này.",
        "Từ chối" or "Yêu cầu chỉnh sửa" => "Đóng đăng ký này, rồi đăng ký hoặc đề xuất lại.",
        "Đã đóng" => "Có thể đăng ký đề tài mới nếu đợt còn mở.",
        _ => "Chọn một đề tài đang Mở, hoặc tự đề xuất."
    };

    void VeChip(string? tt)
    {
        _chip.Controls.Clear();
        if (string.IsNullOrEmpty(tt))
        {
            _chip.Controls.Add(Chip("Chưa đăng ký", false));
            return;
        }
        foreach (var s in new[] { "Chờ", "Đã duyệt", "Từ chối", "Yêu cầu chỉnh sửa", "Đã đóng" })
            _chip.Controls.Add(Chip(s, s == tt));
    }

    static Label Chip(string text, bool bat) => new()
    {
        Text = text,
        AutoSize = true,
        Margin = new Padding(0, 0, 8, 0),
        Padding = new Padding(10, 4, 10, 4),
        Font = bat ? Mau.ChuDam : Mau.ChuNho,
        ForeColor = bat ? Color.White : Mau.Phu,
        BackColor = bat ? Mau.Navy : Mau.Nen
    };

    void CapNhatNut()
    {
        var dot = BoLoc.HienTai;
        var row = Luoi.Dong(_deTai);
        string? cuaSo = null;
        if (string.IsNullOrEmpty(dot.Ma)) cuaSo = "Hãy chọn một đợt cụ thể trên thanh trên.";
        else if (!dot.DangMo) cuaSo = "Đợt này không ở trạng thái Đang mở.";
        else if (!dot.TrongCuaSo) cuaSo = $"Ngoài thời gian đăng ký ({dot.Mo:dd/MM/yyyy} – {dot.Dong:dd/MM/yyyy}).";

        string? lyDoDk = cuaSo;
        if (lyDoDk is null && _tt is "Chờ" or "Đã duyệt")
            lyDoDk = _tt == "Chờ"
                ? "Bạn đang có đăng ký chờ duyệt."
                : "Đăng ký đã duyệt. Muốn đổi đề tài, hãy đóng đăng ký hiện hành.";
        if (lyDoDk is null && row is null) lyDoDk = "Chọn một đề tài trong danh sách.";
        if (lyDoDk is null && row!.Chuoi("TrangThai") != "Mở") lyDoDk = "Chỉ đăng ký được đề tài đang Mở.";
        if (lyDoDk is null && row!.Chuoi("TrangThaiDangKy") is "Chờ" or "Đã duyệt") lyDoDk = "Đề tài đã có sinh viên giữ chỗ.";
        _dk.Dat(lyDoDk is null, lyDoDk);

        string? lyDoMoi = cuaSo ?? (_tt is "Chờ" or "Đã duyệt" ? "Bạn đang có đăng ký hiệu lực." : null);
        _deXuat.Dat(lyDoMoi is null, lyDoMoi);

        string? lyDoDong = _maDk is null
            ? "Chưa có đăng ký trong đợt này."
            : _tt is "Đã duyệt" or "Từ chối" or "Yêu cầu chỉnh sửa" ? null : "Chỉ đóng được đăng ký đã duyệt, bị từ chối hoặc cần chỉnh sửa.";
        _dong.Dat(lyDoDong is null, lyDoDong);
    }

    void DangKy()
    {
        var row = Luoi.Dong(_deTai);
        if (row is null) return;
        if (!HopThoai.Hoi(FindForm()!, $"Đăng ký đề tài \"{row.Chuoi("TenDeTai")}\" với {row.Chuoi("TenGiangVien")}?")) return;
        if (Chay(() => Phien.Goi.DangKyTao(row.Chuoi("MaDeTai")), "Đã gửi đăng ký. Giảng viên hướng dẫn đã được báo."))
            Tai();
    }

    void DeXuat()
    {
        var dot = BoLoc.HienTai;
        if (string.IsNullOrEmpty(dot.Ma)) return;
        var gv = Muc.Tu(Phien.Goi.GiangVien(), "MaGiangVien", "HoTen");
        var ok = HopThoai.Mo(FindForm()!, "Tự đề xuất đề tài",
        [
            new ONhap { Khoa = "ten", Nhan = "Tên đề tài", Kieu = KieuO.Chu, BatBuoc = true },
            new ONhap { Khoa = "mo", Nhan = "Mô tả (mục tiêu, nội dung, công nghệ — ít nhất 20 ký tự)", Kieu = KieuO.NhieuDong, BatBuoc = true, Dong = 6 },
            new ONhap { Khoa = "loai", Nhan = "Loại", Kieu = KieuO.Chon, BatBuoc = true, Muc = Muc.CoDinh("Ứng dụng", "Nghiên cứu"), GiaTri = "Ứng dụng" },
            new ONhap { Khoa = "gv", Nhan = "Giảng viên hướng dẫn mong muốn", Kieu = KieuO.Chon, BatBuoc = true, Muc = gv }
        ], d =>
        {
            if (d.Chuoi("mo").Length < 20) return "Mô tả cần ít nhất 20 ký tự để người duyệt xem xét.";
            Phien.Goi.DeTaiDeXuat(dot.Ma!, d.Chuoi("ten"), d.Chuoi("mo"), d.Ma("loai"), d.Ma("gv"));
            return null;
        });
        if (ok) { Bao("Đã gửi đề xuất và đăng ký.", true); Tai(); }
    }

    void DongDangKy()
    {
        if (_maDk is null) return;
        var ok = HopThoai.Mo(FindForm()!, "Đóng đăng ký",
        [
            new ONhap { Khoa = "ghi", Nhan = "Sau khi đóng, bạn có thể đăng ký đề tài khác trong thời gian đợt còn mở.", Kieu = KieuO.GhiChu },
            new ONhap { Khoa = "ly", Nhan = "Lý do đóng", Kieu = KieuO.NhieuDong, BatBuoc = true, Dong = 4 }
        ], d =>
        {
            Phien.Goi.DangKyDong(_maDk, d.Chuoi("ly"));
            return null;
        });
        if (ok) { Bao("Đã đóng đăng ký.", true); Tai(); }
    }

    void XemMoTa()
    {
        var row = Luoi.Dong(_deTai);
        if (row is null) return;
        HopThoai.Xem(FindForm()!, row.Chuoi("TenDeTai"),
            $"GVHD: {row.Chuoi("TenGiangVien")}\nLoại: {row.Chuoi("LoaiDeTai")}\nNguồn: {row.Chuoi("NguonDeXuat")}\n\n{row.Chuoi("MoTa")}");
    }
}

sealed class DeTaiQuanLyPage : Trang
{
    readonly bool _tatCa;
    readonly TextBox _tim;
    readonly DataGridView _luoi = Luoi.Tao();
    NutBam _sua = null!;
    NutBam _xoa = null!;

    public DeTaiQuanLyPage(bool tatCa)
    {
        _tatCa = tatCa;
        DatTieuDe(tatCa ? "Đề tài" : "Đề tài của tôi",
            tatCa ? "Trưởng bộ môn cập nhật mọi đề tài trong đợt." : "Bạn chỉ tạo và sửa đề tài do mình hướng dẫn.");
        ThemNut("Thêm đề tài", () => Luu(null), KieuNut.Chinh);
        _sua = ThemNut("Sửa", () => Luu(Luoi.Dong(_luoi)));
        if (tatCa) _xoa = ThemNut("Xóa", Xoa, KieuNut.Nguy);
        ThemNut("Xem mô tả", Xem);
        ThemNut("Xuất CSV", () => Luoi.XuatCsv(FindForm()!, _luoi, "de-tai.csv"));
        _tim = Kit.OTim("Tìm đề tài...");
        _tim.TextChanged += (_, _) => Luoi.Loc(_luoi, _tim.Text);
        _luoi.SelectionChanged += (_, _) => CapNhat();
        _luoi.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) Luu(Luoi.Dong(_luoi)); };
        var thanh = new Panel { Dock = DockStyle.Top, Height = 40, BackColor = Mau.Nen };
        _tim.Location = new Point(0, 4);
        thanh.Controls.Add(_tim);
        var vien = new Panel { Dock = DockStyle.Fill, BackColor = Mau.Trang, Padding = new Padding(1) };
        vien.Controls.Add(_luoi);
        Than.Controls.Add(vien);
        Than.Controls.Add(thanh);
    }

    public override void Tai()
    {
        var gv = _tatCa ? null : Phien.Toi.MaGiangVien;
        Chay(() => Luoi.Gan(_luoi, Phien.Goi.DeTai(BoLoc.HienTai.Ma, gv),
            new Cot("MaDeTai", "Mã", 90),
            new Cot("TenDeTai", "Tên đề tài", 380, Gian: true, BocDong: true),
            new Cot("LoaiDeTai", "Loại", 110),
            new Cot("TrangThai", "Trạng thái", 110),
            new Cot("TenGiangVien", "GVHD", 160),
            new Cot("NguonDeXuat", "Nguồn", 110),
            new Cot("HoTenSVDangKy", "Sinh viên", 160)));
        if (_tim.TextLength > 0) Luoi.Loc(_luoi, _tim.Text);
        CapNhat();
    }

    void CapNhat()
    {
        var co = Luoi.Dong(_luoi) is not null;
        _sua.Dat(co, co ? null : "Chọn một đề tài.");
        if (_tatCa) _xoa.Dat(co, co ? null : "Chọn một đề tài.");
    }

    void Luu(DataRow? row)
    {
        var dotMac = row?.Chuoi("MaDot") ?? BoLoc.HienTai.Ma ?? "";
        var gvMac = row?.Chuoi("MaGiangVien") ?? Phien.Toi.MaGiangVien ?? "";
        var laDeXuat = row?.Chuoi("TrangThai") == "Đề xuất";
        var ok = HopThoai.Mo(FindForm()!, row is null ? "Thêm đề tài" : "Sửa đề tài",
        [
            new ONhap { Khoa = "ten", Nhan = "Tên đề tài", Kieu = KieuO.Chu, BatBuoc = true, GiaTri = row?.Chuoi("TenDeTai") },
            new ONhap { Khoa = "mo", Nhan = "Mô tả", Kieu = KieuO.NhieuDong, GiaTri = row?.Chuoi("MoTa"), Dong = 5 },
            new ONhap { Khoa = "loai", Nhan = "Loại", Kieu = KieuO.Chon, BatBuoc = true, Muc = Muc.CoDinh("Ứng dụng", "Nghiên cứu"), GiaTri = row?.Chuoi("LoaiDeTai") is { Length: > 0 } l ? l : "Ứng dụng" },
            new ONhap { Khoa = "dot", Nhan = "Đợt", Kieu = KieuO.Chon, BatBuoc = true, Muc = Muc.Tu(Phien.Goi.CacDot(), "MaDot", "TenDot"), GiaTri = dotMac },
            new ONhap { Khoa = "gv", Nhan = "Giảng viên hướng dẫn", Kieu = KieuO.Chon, BatBuoc = true, ChiDoc = !_tatCa, Muc = Muc.Tu(Phien.Goi.GiangVien(), "MaGiangVien", "HoTen"), GiaTri = gvMac },
            new ONhap { Khoa = "tt", Nhan = "Trạng thái", Kieu = KieuO.Chon, BatBuoc = true, ChiDoc = laDeXuat, Muc = Muc.CoDinh("Mở", "Đóng"), GiaTri = laDeXuat ? "Mở" : row?.Chuoi("TrangThai") is { Length: > 0 } t ? t : "Mở" },
            new ONhap { Khoa = "ghi", Nhan = laDeXuat ? "Đề tài sinh viên đề xuất giữ trạng thái Đề xuất cho đến khi đăng ký được duyệt." : "Đề tài đang có sinh viên đăng ký thì không đổi được GVHD hoặc đợt.", Kieu = KieuO.GhiChu }
        ], d =>
        {
            Phien.Goi.DeTaiLuu(row?.Chuoi("MaDeTai"), d.Chuoi("ten"), d.Opt("mo"), d.Ma("loai"), d.Ma("dot"), d.Ma("gv"), d.Ma("tt"));
            return null;
        });
        if (ok) { Bao("Đã lưu đề tài.", true); Tai(); }
    }

    void Xoa()
    {
        var row = Luoi.Dong(_luoi);
        if (row is null) return;
        if (!HopThoai.Hoi(FindForm()!, $"Xóa đề tài {row.Chuoi("MaDeTai")}?")) return;
        if (Chay(() => Phien.Goi.DanhMucXoa("DETAI", row.Chuoi("MaDeTai")), "Đã xóa đề tài.")) Tai();
    }

    void Xem()
    {
        var row = Luoi.Dong(_luoi);
        if (row is null) return;
        HopThoai.Xem(FindForm()!, row.Chuoi("TenDeTai"), row.Chuoi("MoTa"));
    }
}
