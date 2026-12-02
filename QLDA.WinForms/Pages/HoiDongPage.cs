namespace QLDA.WinForms;

sealed class HoiDongPage : Trang
{
    readonly DataGridView _hd = Luoi.Tao();
    readonly DataGridView _tv = Luoi.Tao();
    readonly DataGridView _bv = Luoi.Tao();
    readonly TextBox _tim;
    NutBam _sua = null!;
    NutBam _xoaHd = null!;
    NutBam _themTv = null!;
    NutBam _xoaTv = null!;
    NutBam _xep = null!;
    NutBam _doi = null!;
    NutBam _huy = null!;
    bool _dangNap;

    public HoiDongPage()
    {
        DatTieuDe("Hội đồng và lịch bảo vệ", "Mỗi hội đồng một chủ tịch, một thư ký. GVHD không làm phản biện sinh viên của mình. Buổi đã có phiếu chấm thì không đổi lịch.");
        ThemNut("Thêm hội đồng", () => LuuHoiDong(null), KieuNut.Chinh);
        _sua = ThemNut("Sửa hội đồng", () => LuuHoiDong(Luoi.Dong(_hd)));
        _xoaHd = ThemNut("Xóa hội đồng", XoaHoiDong, KieuNut.Nguy);
        _themTv = ThemNut("Thêm thành viên", ThemThanhVien);
        _xoaTv = ThemNut("Xóa thành viên", XoaThanhVien, KieuNut.Nguy);
        _xep = ThemNut("Xếp lịch", () => Xep(null));
        _doi = ThemNut("Đổi lịch", () => Xep(Luoi.Dong(_bv)));
        _huy = ThemNut("Hủy lịch", HuyLich, KieuNut.Nguy);
        ThemNut("Xuất CSV", () => Luoi.XuatCsv(FindForm()!, _bv.Rows.Count > 0 ? _bv : _hd, "hoi-dong.csv"));

        _tim = Kit.OTim("Tìm hội đồng...");
        _tim.TextChanged += (_, _) => Luoi.Loc(_hd, _tim.Text);
        var thanh = new Panel { Dock = DockStyle.Top, Height = 36, BackColor = Mau.Nen };
        _tim.Location = new Point(0, 2);
        thanh.Controls.Add(_tim);

        var split = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = Mau.Nen };
        split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
        split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
        split.Controls.Add(CotLuoi("Hội đồng", _hd), 0, 0);
        var phai = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, BackColor = Mau.Nen };
        phai.RowStyles.Add(new RowStyle(SizeType.Percent, 46));
        phai.RowStyles.Add(new RowStyle(SizeType.Percent, 54));
        phai.Controls.Add(CotLuoi("Thành viên", _tv), 0, 0);
        phai.Controls.Add(CotLuoi("Buổi bảo vệ", _bv), 0, 1);
        split.Controls.Add(phai, 1, 0);

        _hd.SelectionChanged += (_, _) => { if (!_dangNap) NapChiTiet(); };
        _tv.SelectionChanged += (_, _) => CapNhat();
        _bv.SelectionChanged += (_, _) => CapNhat();
        Than.Controls.Add(split);
        Than.Controls.Add(thanh);
    }

    static Panel Vien(Control c)
    {
        var p = new Panel { Dock = DockStyle.Fill, BackColor = Mau.Trang, Padding = new Padding(1) };
        c.Dock = DockStyle.Fill;
        p.Controls.Add(c);
        return p;
    }

    static Control CotLuoi(string tieu, DataGridView luoi)
    {
        var hop = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 0, 8, 0), BackColor = Mau.Nen };
        hop.Controls.Add(Vien(luoi));
        hop.Controls.Add(new Label { Text = tieu, Dock = DockStyle.Top, Height = 28, Font = Mau.ChuDam, TextAlign = ContentAlignment.BottomLeft });
        return hop;
    }

    public override void Tai()
    {
        var giu = Luoi.Dong(_hd)?.Chuoi("MaHoiDong");
        _dangNap = true;
        Chay(() => Luoi.Gan(_hd, Phien.Goi.HoiDong(BoLoc.HienTai.Ma),
            new Cot("MaHoiDong", "Mã", 70),
            new Cot("TenHoiDong", "Hội đồng", 200, true),
            new Cot("NgayBaoVe", "Ngày", 100),
            new Cot("DiaDiem", "Địa điểm", 120),
            new Cot("SoThanhVien", "Thành viên", 90),
            new Cot("SoBuoiBaoVe", "Buổi", 60),
            new Cot("DaCongBo", "Đã công bố", 100)));
        _dangNap = false;
        if (giu is not null)
        {
            foreach (DataGridViewRow row in _hd.Rows)
                if (row.DataBoundItem is DataRowView v && v.Row.Chuoi("MaHoiDong") == giu)
                {
                    var cell = row.Cells.Cast<DataGridViewCell>().FirstOrDefault(c => c.Visible);
                    if (cell is not null) _hd.CurrentCell = cell;
                    break;
                }
        }
        NapChiTiet();
    }

    void NapChiTiet()
    {
        var row = Luoi.Dong(_hd);
        if (row is null)
        {
            Luoi.Gan(_tv, new DataTable());
            Luoi.Gan(_bv, new DataTable());
        }
        else
        {
            var ma = row.Chuoi("MaHoiDong");
            Luoi.Gan(_tv, Phien.Goi.ThanhVien(ma),
                new Cot("HoTen", "Giảng viên", 180, true),
                new Cot("HocVi", "Học vị", 100),
                new Cot("VaiTro", "Vai trò", 110));
            Luoi.Gan(_bv, Phien.Goi.LichHoiDong(ma),
                new Cot("GioBatDau", "Giờ", 70),
                new Cot("PhongBaoVe", "Phòng", 90),
                new Cot("HoTenSV", "Sinh viên", 150),
                new Cot("TenDeTai", "Đề tài", 200, true),
                new Cot("KetQua", "Kết quả", 110),
                new Cot("SoPhieuCham", "Phiếu", 60));
        }
        CapNhat();
    }

    bool KhoaCongBo(out string? ly)
    {
        var row = Luoi.Dong(_hd);
        if (row is null) { ly = "Chọn một hội đồng."; return true; }
        if (row.Bit("DaCongBo")) { ly = "Đợt đã công bố kết quả, không sửa hội đồng."; return true; }
        ly = null;
        return false;
    }

    void CapNhat()
    {
        var coHd = !KhoaCongBo(out var ly);
        _sua.Dat(coHd, ly);
        _xoaHd.Dat(coHd, ly);
        _themTv.Dat(coHd, ly);
        var coTv = coHd && Luoi.Dong(_tv) is not null;
        _xoaTv.Dat(coTv, coTv ? null : ly ?? "Chọn thành viên cần xóa.");
        _xep.Dat(coHd, ly);
        var buoi = Luoi.Dong(_bv);
        var coBuoi = coHd && buoi is not null && buoi.So("SoPhieuCham") == 0;
        var lyBuoi = buoi is null ? "Chọn một buổi." : buoi.So("SoPhieuCham") > 0 ? "Buổi đã có phiếu chấm." : ly;
        _doi.Dat(coBuoi, lyBuoi);
        _huy.Dat(coBuoi, lyBuoi);
    }

    void LuuHoiDong(DataRow? row)
    {
        if (row is not null && row.Bit("DaCongBo")) return;
        var dot = row?.Chuoi("MaDot") ?? BoLoc.HienTai.Ma ?? "";
        var ok = HopThoai.Mo(FindForm()!, row is null ? "Thêm hội đồng" : "Sửa hội đồng",
        [
            new ONhap { Khoa = "ten", Nhan = "Tên hội đồng", Kieu = KieuO.Chu, BatBuoc = true, GiaTri = row?.Chuoi("TenHoiDong") },
            new ONhap { Khoa = "dd", Nhan = "Địa điểm", Kieu = KieuO.Chu, GiaTri = row?.Chuoi("DiaDiem") },
            new ONhap { Khoa = "ngay", Nhan = "Ngày bảo vệ", Kieu = KieuO.Ngay, BatBuoc = true, GiaTri = row?.Ngay("NgayBaoVe") ?? DateTime.Today },
            new ONhap { Khoa = "dot", Nhan = "Đợt", Kieu = KieuO.Chon, BatBuoc = true, Muc = Muc.Tu(Phien.Goi.CacDot(), "MaDot", "TenDot"), GiaTri = dot }
        ], d =>
        {
            Phien.Goi.HoiDongLuu(row?.Chuoi("MaHoiDong"), d.Chuoi("ten"), d.Opt("dd"), d.NgayBatBuoc("ngay"), d.Ma("dot"));
            return null;
        });
        if (ok) { Bao("Đã lưu hội đồng.", true); Tai(); }
    }

    void XoaHoiDong()
    {
        var row = Luoi.Dong(_hd);
        if (row is null || row.Bit("DaCongBo")) return;
        if (!HopThoai.Hoi(FindForm()!, "Xóa hội đồng " + row.Chuoi("TenHoiDong") + "?")) return;
        if (Chay(() => Phien.Goi.DanhMucXoa("HOIDONG", row.Chuoi("MaHoiDong")), "Đã xóa hội đồng.")) Tai();
    }

    void ThemThanhVien()
    {
        var hd = Luoi.Dong(_hd);
        if (hd is null || hd.Bit("DaCongBo")) return;
        var ok = HopThoai.Mo(FindForm()!, "Thêm thành viên",
        [
            new ONhap { Khoa = "gv", Nhan = "Giảng viên", Kieu = KieuO.Chon, BatBuoc = true, Muc = Muc.Tu(Phien.Goi.GiangVien(), "MaGiangVien", "HoTen") },
            new ONhap { Khoa = "vt", Nhan = "Vai trò", Kieu = KieuO.Chon, BatBuoc = true, Muc = Muc.CoDinh("Chủ tịch", "Thư ký", "Ủy viên", "Phản biện"), GiaTri = "Ủy viên" },
            new ONhap { Khoa = "ghi", Nhan = "Mỗi hội đồng chỉ một Chủ tịch và một Thư ký. Phản biện không được là GVHD của sinh viên bảo vệ tại hội đồng này.", Kieu = KieuO.GhiChu }
        ], d =>
        {
            Phien.Goi.ThemThanhVien(hd.Chuoi("MaHoiDong"), d.Ma("gv"), d.Ma("vt"));
            return null;
        });
        if (ok) { Bao("Đã phân công thành viên.", true); Tai(); }
    }

    void XoaThanhVien()
    {
        var hd = Luoi.Dong(_hd);
        var tv = Luoi.Dong(_tv);
        if (hd is null || tv is null) return;
        if (!HopThoai.Hoi(FindForm()!, $"Xóa {tv.Chuoi("HoTen")} khỏi hội đồng?")) return;
        if (Chay(() => Phien.Goi.XoaThanhVien(hd.Chuoi("MaHoiDong"), tv.Chuoi("MaGiangVien")), "Đã xóa thành viên.")) Tai();
    }

    void Xep(DataRow? buoi)
    {
        var hd = Luoi.Dong(_hd);
        if (hd is null || hd.Bit("DaCongBo")) return;
        var dot = hd.Chuoi("MaDot");
        List<MucChon> sv;
        if (buoi is null)
            sv = Muc.Tu(Phien.Goi.DangKyDuDieuKien(dot), "MaDangKy", "HienThi", kemMa: false);
        else
            sv = [new MucChon(buoi.Chuoi("MaDangKy"), buoi.Chuoi("HoTenSV") + " — " + buoi.Chuoi("TenDeTai"))];
        if (sv.Count == 0)
        {
            BaoTin("Chưa có sinh viên đủ điều kiện: đã duyệt, GVHD xác nhận, có sản phẩm hợp lệ và chưa có lịch.");
            return;
        }
        var hoi = Phien.Goi.HoiDong(dot);
        var ok = HopThoai.Mo(FindForm()!, buoi is null ? "Xếp lịch bảo vệ" : "Đổi lịch bảo vệ",
        [
            new ONhap { Khoa = "sv", Nhan = "Sinh viên", Kieu = KieuO.Chon, BatBuoc = true, ChiDoc = buoi is not null, Muc = sv, GiaTri = buoi?.Chuoi("MaDangKy") },
            new ONhap { Khoa = "hd", Nhan = "Hội đồng", Kieu = KieuO.Chon, BatBuoc = true, Muc = Muc.Tu(hoi, "MaHoiDong", "TenHoiDong"), GiaTri = hd.Chuoi("MaHoiDong") },
            new ONhap { Khoa = "gio", Nhan = "Giờ bắt đầu", Kieu = KieuO.Gio, BatBuoc = true, GiaTri = buoi?["GioBatDau"] is TimeSpan ts ? ts : new TimeSpan(8, 0, 0) },
            new ONhap { Khoa = "phong", Nhan = "Phòng", Kieu = KieuO.Chu, BatBuoc = true, GiaTri = buoi?.Chuoi("PhongBaoVe") ?? hd.Chuoi("DiaDiem") }
        ], d =>
        {
            Phien.Goi.XepLich(d.Ma("sv"), d.Ma("hd"), d.Gio("gio"), d.Chuoi("phong"));
            return null;
        });
        if (ok) { Bao("Đã xếp lịch. Sinh viên nhận thông báo.", true); Tai(); }
    }

    void HuyLich()
    {
        var buoi = Luoi.Dong(_bv);
        if (buoi is null || buoi.So("SoPhieuCham") > 0) return;
        if (!HopThoai.Hoi(FindForm()!, "Hủy lịch bảo vệ của " + buoi.Chuoi("HoTenSV") + "?")) return;
        if (Chay(() => Phien.Goi.HuyLich(buoi.Chuoi("MaBaoVe")), "Đã hủy lịch.")) Tai();
    }
}

sealed class CongBoPage : Trang
{
    readonly DataGridView _luoi = Luoi.Tao();
    NutBam _nut = null!;

    public CongBoPage()
    {
        DatTieuDe("Công bố kết quả", "Đạt khi điểm trung bình từ 5,0. Công bố một lần, khóa điểm và không hoàn tác.");
        _nut = ThemNut("Công bố đợt này", CongBo, KieuNut.Chinh);
        ThemNut("Xuất CSV", () => Luoi.XuatCsv(FindForm()!, _luoi, "cong-bo.csv"));
        var vien = new Panel { Dock = DockStyle.Fill, BackColor = Mau.Trang, Padding = new Padding(1) };
        vien.Controls.Add(_luoi);
        Than.Controls.Add(vien);
    }

    public override void Tai()
    {
        var dot = BoLoc.HienTai;
        Chay(() => Luoi.Gan(_luoi, Phien.Goi.ThongKe(dot.Ma),
            new Cot("TenDot", "Đợt", 280, true),
            new Cot("TrangThaiDot", "Trạng thái", 110),
            new Cot("SoBuoiBaoVe", "Buổi bảo vệ", 110),
            new Cot("SoDat", "Số đạt", 80),
            new Cot("DiemTrungBinh", "Điểm TB", 90),
            new Cot("DaCongBo", "Đã công bố", 110)));
        if (string.IsNullOrEmpty(dot.Ma)) _nut.Dat(false, "Hãy chọn một đợt cụ thể trên thanh trên.");
        else if (dot.DaCongBo) _nut.Dat(false, "Kết quả của đợt đã được công bố.");
        else _nut.Dat(true, null);
    }

    void CongBo()
    {
        var dot = BoLoc.HienTai;
        if (string.IsNullOrEmpty(dot.Ma) || dot.DaCongBo) return;
        if (!HopThoai.Hoi(FindForm()!, "Công bố kết quả đợt này? Mọi buổi phải đã có phiếu chấm. Thao tác không hoàn tác.")) return;
        if (!Chay(() => Phien.Goi.CongBo(dot.Ma), "Đã công bố. Sinh viên nhận thông báo.")) return;
        CuaSo.NapLaiDot?.Invoke(dot.Ma);
        Tai();
    }
}
