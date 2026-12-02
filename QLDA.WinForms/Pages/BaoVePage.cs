namespace QLDA.WinForms;

sealed class KetQuaPage : Trang
{
    readonly DataGridView _luoi = Luoi.Tao();

    public KetQuaPage()
    {
        DatTieuDe("Lịch và kết quả", "Lịch bảo vệ hiện ngay khi được xếp. Điểm và kết quả chỉ hiện sau khi trưởng bộ môn công bố.");
        ThemNut("Xuất CSV", () => Luoi.XuatCsv(FindForm()!, _luoi, "lich-bao-ve.csv"));
        var vien = new Panel { Dock = DockStyle.Fill, BackColor = Mau.Trang, Padding = new Padding(1) };
        vien.Controls.Add(_luoi);
        _luoi.CellFormatting += AnDiem;
        Than.Controls.Add(vien);
    }

    public override void Tai() =>
        Chay(() => Luoi.Gan(_luoi, Phien.Goi.LichSinhVien(Phien.Toi.MaSinhVien!, BoLoc.HienTai.Ma),
            new Cot("TenDeTai", "Đề tài", 280, true),
            new Cot("TenGVHD", "GVHD", 160),
            new Cot("TenHoiDong", "Hội đồng", 180),
            new Cot("NgayBaoVe", "Ngày", 110),
            new Cot("GioBatDau", "Giờ", 70),
            new Cot("PhongBaoVe", "Phòng", 100),
            new Cot("DiemTrungBinh", "Điểm", 80),
            new Cot("KetQua", "Kết quả", 120)));

    void AnDiem(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0) return;
        var ten = _luoi.Columns[e.ColumnIndex].Name;
        if (ten is not ("DiemTrungBinh" or "KetQua")) return;
        if (_luoi.Rows[e.RowIndex].DataBoundItem is not DataRowView v) return;
        if (v.Row.Table.Columns.Contains("DaCongBo") && !v.Row.Bit("DaCongBo"))
        {
            e.Value = "Chưa công bố";
            e.FormattingApplied = true;
        }
    }
}

sealed class XacNhanPage : Trang
{
    readonly DataGridView _luoi = Luoi.Tao();
    NutBam _nut = null!;

    public XacNhanPage()
    {
        DatTieuDe("Đủ điều kiện bảo vệ", "Xác nhận khi sinh viên đã hoàn thành phần hướng dẫn. Xếp lịch còn cần sản phẩm hợp lệ.");
        _nut = ThemNut("Xác nhận đủ điều kiện", XacNhan, KieuNut.Chinh);
        ThemNut("Xuất CSV", () => Luoi.XuatCsv(FindForm()!, _luoi, "du-dieu-kien.csv"));
        var vien = new Panel { Dock = DockStyle.Fill, BackColor = Mau.Trang, Padding = new Padding(1) };
        vien.Controls.Add(_luoi);
        _luoi.SelectionChanged += (_, _) => CapNhat();
        Than.Controls.Add(vien);
    }

    public override void Tai()
    {
        Chay(() => Luoi.Gan(_luoi, Phien.Goi.ChoXacNhan(Phien.Toi.MaGiangVien!, BoLoc.HienTai.Ma),
            new Cot("HoTenSV", "Sinh viên", 180),
            new Cot("MaLop", "Lớp", 110),
            new Cot("TenDeTai", "Đề tài", 320, true),
            new Cot("SanPhamHopLe", "Sản phẩm hợp lệ", 140),
            new Cot("DuDieuKienBV", "Đã xác nhận", 120),
            new Cot("NgayXacNhan", "Ngày xác nhận", 140)));
        CapNhat();
    }

    void CapNhat()
    {
        var row = Luoi.Dong(_luoi);
        if (row is null) { _nut.Dat(false, "Chọn một sinh viên."); return; }
        if (row.Bit("DuDieuKienBV")) { _nut.Dat(false, "Đã xác nhận đủ điều kiện."); return; }
        _nut.Dat(true, row.So("SanPhamHopLe") == 0 ? "Chưa có sản phẩm hợp lệ. Vẫn xác nhận được, nhưng chưa xếp lịch bảo vệ." : null);
    }

    void XacNhan()
    {
        var row = Luoi.Dong(_luoi);
        if (row is null) return;
        var them = row.So("SanPhamHopLe") == 0 ? " Sinh viên chưa có sản phẩm hợp lệ." : "";
        if (!HopThoai.Hoi(FindForm()!, $"Xác nhận {row.Chuoi("HoTenSV")} đủ điều kiện bảo vệ?{them}")) return;
        if (Chay(() => Phien.Goi.XacNhanDuDieuKien(row.Chuoi("MaDangKy")), "Đã xác nhận đủ điều kiện bảo vệ.")) Tai();
    }
}

sealed class ChamDiemPage : Trang
{
    readonly DataGridView _luoi = Luoi.Tao();
    NutBam _cham = null!;

    public ChamDiemPage()
    {
        DatTieuDe("Chấm bảo vệ", "Chỉ buổi bạn là thành viên hội đồng. Sau khi công bố thì không sửa điểm.");
        _cham = ThemNut("Nhập phiếu chấm", Cham, KieuNut.Chinh);
        ThemNut("Xem các phiếu", XemPhieu);
        ThemNut("Xuất CSV", () => Luoi.XuatCsv(FindForm()!, _luoi, "cham-diem.csv"));
        var vien = new Panel { Dock = DockStyle.Fill, BackColor = Mau.Trang, Padding = new Padding(1) };
        vien.Controls.Add(_luoi);
        _luoi.SelectionChanged += (_, _) => CapNhat();
        _luoi.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0 && _cham.Nut.Enabled) Cham(); };
        Than.Controls.Add(vien);
    }

    public override void Tai()
    {
        Chay(() => Luoi.Gan(_luoi, Phien.Goi.BuoiCham(Phien.Toi.MaGiangVien!, BoLoc.HienTai.Ma),
            new Cot("NgayBaoVe", "Ngày", 110),
            new Cot("GioBatDau", "Giờ", 70),
            new Cot("HoTenSV", "Sinh viên", 170),
            new Cot("TenDeTai", "Đề tài", 260, true),
            new Cot("VaiTro", "Vai trò của tôi", 130),
            new Cot("TongDiem", "Điểm của tôi", 110),
            new Cot("DiemTrungBinh", "Điểm TB", 90),
            new Cot("DaCongBo", "Đã công bố", 110)));
        CapNhat();
    }

    void CapNhat()
    {
        var row = Luoi.Dong(_luoi);
        if (row is null) { _cham.Dat(false, "Chọn một buổi bảo vệ."); return; }
        if (row.Bit("DaCongBo")) { _cham.Dat(false, "Đợt đã công bố kết quả, phiếu chấm đã khóa."); return; }
        _cham.Dat(true, null);
    }

    void Cham()
    {
        var row = Luoi.Dong(_luoi);
        if (row is null || row.Bit("DaCongBo")) return;
        var ok = HopThoai.Mo(FindForm()!, "Phiếu chấm — " + row.Chuoi("HoTenSV"),
        [
            new ONhap { Khoa = "ghi", Nhan = $"{row.Chuoi("TenDeTai")}\nVai trò: {row.Chuoi("VaiTro")}. Mỗi ý 0 đến 10. Tổng là trung bình ba ý, làm tròn 1 chữ số.", Kieu = KieuO.GhiChu },
            new ONhap { Khoa = "nd", Nhan = "Điểm nội dung", Kieu = KieuO.SoThapPhan, BatBuoc = true, Min = 0, Max = 10, Buoc = 0.1m, SoLe = 1, GiaTri = row.Le("DiemNoiDung") ?? 0 },
            new ONhap { Khoa = "tt", Nhan = "Điểm thuyết trình", Kieu = KieuO.SoThapPhan, BatBuoc = true, Min = 0, Max = 10, Buoc = 0.1m, SoLe = 1, GiaTri = row.Le("DiemThuyetTrinh") ?? 0 },
            new ONhap { Khoa = "pb", Nhan = "Điểm phản biện", Kieu = KieuO.SoThapPhan, BatBuoc = true, Min = 0, Max = 10, Buoc = 0.1m, SoLe = 1, GiaTri = row.Le("DiemPhanBien") ?? 0 },
            new ONhap { Khoa = "nx", Nhan = "Nhận xét", Kieu = KieuO.NhieuDong, GiaTri = row.Chuoi("NhanXet"), Dong = 4 }
        ], d =>
        {
            Phien.Goi.ChamDiem(row.Chuoi("MaBaoVe"), d.Le("nd"), d.Le("tt"), d.Le("pb"), d.Opt("nx"));
            return null;
        });
        if (ok) { Bao("Đã lưu phiếu chấm.", true); Tai(); }
    }

    void XemPhieu()
    {
        var row = Luoi.Dong(_luoi);
        if (row is null) return;
        var t = Phien.Goi.PhieuCham(row.Chuoi("MaBaoVe"));
        if (t.Rows.Count == 0) { BaoTin("Buổi này chưa có phiếu chấm."); return; }
        var sb = new System.Text.StringBuilder();
        foreach (DataRow r in t.Rows)
            sb.AppendLine($"{r.Chuoi("TenGiangVien")} ({r.Chuoi("VaiTro")}): {r.Chuoi("TongDiem")} — {r.Chuoi("NhanXet")}");
        HopThoai.Xem(FindForm()!, "Các phiếu chấm", sb.ToString());
    }
}
