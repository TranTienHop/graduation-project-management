namespace QLDA.WinForms;

sealed class DotPage : Trang
{
    readonly DataGridView _dot = Luoi.Tao();
    readonly DataGridView _cv = Luoi.Tao();
    NutBam _suaDot = null!;
    NutBam _xoaDot = null!;
    NutBam _suaCv = null!;
    NutBam _xoaCv = null!;

    public DotPage()
    {
        DatTieuDe("Đợt và công việc", "Ngày mở đăng ký phải trước ngày đóng. Công việc mới được giao cho các đăng ký đã duyệt của đợt.");
        ThemNut("Thêm đợt", () => LuuDot(null), KieuNut.Chinh);
        _suaDot = ThemNut("Sửa đợt", () => LuuDot(Luoi.Dong(_dot)));
        _xoaDot = ThemNut("Xóa đợt", () => Xoa("DOTDOAN", Luoi.Dong(_dot), "MaDot"), KieuNut.Nguy);
        ThemNut("Thêm công việc", () => LuuViec(null));
        _suaCv = ThemNut("Sửa công việc", () => LuuViec(Luoi.Dong(_cv)));
        _xoaCv = ThemNut("Xóa công việc", () => Xoa("CONGVIEC", Luoi.Dong(_cv), "MaCongViec"), KieuNut.Nguy);

        var split = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, BackColor = Mau.Nen };
        split.RowStyles.Add(new RowStyle(SizeType.Percent, 48));
        split.RowStyles.Add(new RowStyle(SizeType.Percent, 52));
        split.Controls.Add(Khoi("Đợt đồ án", _dot), 0, 0);
        split.Controls.Add(Khoi("Công việc của đợt đang chọn", _cv), 0, 1);
        _dot.SelectionChanged += (_, _) => NapViec();
        _dot.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) LuuDot(Luoi.Dong(_dot)); };
        _cv.SelectionChanged += (_, _) => CapNhat();
        Than.Controls.Add(split);
    }

    static Control Khoi(string tieu, DataGridView luoi)
    {
        var hop = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 0, 0, 8), BackColor = Mau.Nen };
        var vien = new Panel { Dock = DockStyle.Fill, BackColor = Mau.Trang, Padding = new Padding(1) };
        luoi.Dock = DockStyle.Fill;
        vien.Controls.Add(luoi);
        hop.Controls.Add(vien);
        hop.Controls.Add(new Label { Text = tieu, Dock = DockStyle.Top, Height = 28, Font = Mau.ChuDam, TextAlign = ContentAlignment.BottomLeft });
        return hop;
    }

    public override void Tai()
    {
        var giu = Luoi.Dong(_dot)?.Chuoi("MaDot") ?? BoLoc.HienTai.Ma;
        Chay(() => Luoi.Gan(_dot, Phien.Goi.CacDot(),
            new Cot("MaDot", "Mã", 80),
            new Cot("TenDot", "Đợt", 280, true),
            new Cot("TrangThaiDot", "Trạng thái", 110),
            new Cot("NgayMoDK", "Mở đăng ký", 120),
            new Cot("NgayDongDK", "Đóng đăng ký", 120),
            new Cot("HanNopSanPham", "Hạn sản phẩm", 120),
            new Cot("NgayBatDauBaoVe", "Bắt đầu bảo vệ", 130),
            new Cot("DaCongBo", "Đã công bố", 100)));
        if (giu is not null)
        {
            foreach (DataGridViewRow row in _dot.Rows)
                if (row.DataBoundItem is DataRowView v && v.Row.Chuoi("MaDot") == giu)
                { row.Selected = true; break; }
        }
        NapViec();
    }

    void NapViec()
    {
        var row = Luoi.Dong(_dot);
        if (row is null) Luoi.Gan(_cv, new DataTable());
        else Luoi.Gan(_cv, Phien.Goi.CongViecDot(row.Chuoi("MaDot")),
            new Cot("MaCongViec", "Mã", 80),
            new Cot("TenCongViec", "Công việc", 280, true),
            new Cot("NgayBatDau", "Bắt đầu", 110),
            new Cot("NgayKetThuc", "Kết thúc", 110),
            new Cot("HanNopBaoCao", "Hạn báo cáo", 120));
        CapNhat();
    }

    void CapNhat()
    {
        var coDot = Luoi.Dong(_dot) is not null;
        _suaDot.Dat(coDot, coDot ? null : "Chọn một đợt.");
        _xoaDot.Dat(coDot, coDot ? null : "Chọn một đợt.");
        var coCv = Luoi.Dong(_cv) is not null;
        _suaCv.Dat(coCv, coCv ? null : "Chọn một công việc.");
        _xoaCv.Dat(coCv, coCv ? null : "Chọn một công việc.");
    }

    void LuuDot(DataRow? row)
    {
        var hp = Muc.Tu(Phien.Goi.HocPhan(), "MaHocPhan", "TenHocPhan");
        var ok = HopThoai.Mo(FindForm()!, row is null ? "Thêm đợt" : "Sửa đợt",
        [
            new ONhap { Khoa = "ma", Nhan = "Mã đợt", Kieu = KieuO.Chu, BatBuoc = true, ChiDoc = row is not null, GiaTri = row?.Chuoi("MaDot") },
            new ONhap { Khoa = "hp", Nhan = "Học phần", Kieu = KieuO.Chon, BatBuoc = true, Muc = hp, GiaTri = row?.Table.Columns.Contains("MaHocPhan") == true ? row.Chuoi("MaHocPhan") : hp.FirstOrDefault()?.GiaTri },
            new ONhap { Khoa = "hk", Nhan = "Học kỳ (1–3)", Kieu = KieuO.SoNguyen, BatBuoc = true, Min = 1, Max = 3, GiaTri = row is null ? 1 : row.So("HocKi") },
            new ONhap { Khoa = "nam", Nhan = "Năm học (ví dụ 2026-2027)", Kieu = KieuO.Chu, BatBuoc = true, GiaTri = row?.Chuoi("NamHoc") },
            new ONhap { Khoa = "mo", Nhan = "Ngày mở đăng ký", Kieu = KieuO.Ngay, BatBuoc = true, GiaTri = row?.Ngay("NgayMoDK") ?? DateTime.Today },
            new ONhap { Khoa = "dong", Nhan = "Ngày đóng đăng ký", Kieu = KieuO.Ngay, BatBuoc = true, GiaTri = row?.Ngay("NgayDongDK") ?? DateTime.Today.AddDays(14) },
            new ONhap { Khoa = "han", Nhan = "Hạn nộp sản phẩm", Kieu = KieuO.Ngay, NgayTuyChon = true, GiaTri = row?.Ngay("HanNopSanPham") },
            new ONhap { Khoa = "bv", Nhan = "Ngày bắt đầu bảo vệ", Kieu = KieuO.Ngay, NgayTuyChon = true, GiaTri = row?.Ngay("NgayBatDauBaoVe") },
            new ONhap { Khoa = "tt", Nhan = "Trạng thái", Kieu = KieuO.Chon, BatBuoc = true, Muc = Muc.CoDinh("Chuẩn bị", "Đang mở", "Đã đóng"), GiaTri = row?.Chuoi("TrangThaiDot") is { Length: > 0 } t ? t : "Chuẩn bị" }
        ], d =>
        {
            if (d.NgayBatBuoc("mo").Date >= d.NgayBatBuoc("dong").Date)
                return "Ngày mở đăng ký phải trước ngày đóng đăng ký.";
            var maHp = d.Ma("hp");
            if (maHp.Length == 0 && hp.Count > 0) maHp = Convert.ToString(hp[0].GiaTri) ?? "";
            Phien.Goi.DotLuu(d.Chuoi("ma"), maHp, d.So("hk"), d.Chuoi("nam"), d.NgayBatBuoc("mo"), d.NgayBatBuoc("dong"), d.Ngay("han"), d.Ngay("bv"), d.Ma("tt"));
            return null;
        });
        if (!ok) return;
        Bao("Đã lưu đợt.", true);
        CuaSo.NapLaiDot?.Invoke(null);
        Tai();
    }

    void LuuViec(DataRow? row)
    {
        var dot = Luoi.Dong(_dot);
        if (dot is null) { BaoTin("Chọn một đợt trước khi thêm công việc."); return; }
        var ok = HopThoai.Mo(FindForm()!, row is null ? "Thêm công việc" : "Sửa công việc",
        [
            new ONhap { Khoa = "ten", Nhan = "Tên công việc", Kieu = KieuO.Chu, BatBuoc = true, GiaTri = row?.Chuoi("TenCongViec") },
            new ONhap { Khoa = "bd", Nhan = "Ngày bắt đầu", Kieu = KieuO.Ngay, BatBuoc = true, GiaTri = row?.Ngay("NgayBatDau") ?? DateTime.Today },
            new ONhap { Khoa = "kt", Nhan = "Ngày kết thúc", Kieu = KieuO.Ngay, BatBuoc = true, GiaTri = row?.Ngay("NgayKetThuc") ?? DateTime.Today.AddDays(14) },
            new ONhap { Khoa = "han", Nhan = "Hạn nộp báo cáo", Kieu = KieuO.Ngay, BatBuoc = true, GiaTri = row?.Ngay("HanNopBaoCao") ?? DateTime.Today.AddDays(14) }
        ], d =>
        {
            Phien.Goi.CongViecLuu(row?.Chuoi("MaCongViec"), dot.Chuoi("MaDot"), d.Chuoi("ten"), d.NgayBatBuoc("bd"), d.NgayBatBuoc("kt"), d.NgayBatBuoc("han"));
            return null;
        });
        if (ok) { Bao("Đã lưu công việc.", true); NapViec(); }
    }

    void Xoa(string bang, DataRow? row, string cot)
    {
        if (row is null) return;
        if (!HopThoai.Hoi(FindForm()!, "Xóa " + row.Chuoi(cot) + "? Dữ liệu đang được dùng sẽ không xóa được.")) return;
        if (!Chay(() => Phien.Goi.DanhMucXoa(bang, row.Chuoi(cot)), "Đã xóa.")) return;
        if (bang == "DOTDOAN") { CuaSo.NapLaiDot?.Invoke(null); Tai(); }
        else NapViec();
    }
}
