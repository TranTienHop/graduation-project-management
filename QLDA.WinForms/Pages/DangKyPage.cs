namespace QLDA.WinForms;

sealed class DangKyPage : Trang
{
    readonly bool _truong;
    readonly ComboBox _loc = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 200, Font = Mau.ChuThuong };
    readonly TextBox _tim;
    readonly DataGridView _luoi = Luoi.Tao();
    NutBam _duyet = null!;
    NutBam _nx = null!;

    public DangKyPage(bool truong)
    {
        _truong = truong;
        DatTieuDe(truong ? "Duyệt đăng ký" : "Đăng ký cần xử lý",
            truong
                ? "Trưởng bộ môn duyệt, từ chối hoặc yêu cầu chỉnh sửa đăng ký đang Chờ."
                : "Với đề tài của giảng viên, bạn chỉ yêu cầu chỉnh sửa. Với đề tài sinh viên tự đề xuất, bạn được duyệt hoặc từ chối.");
        _duyet = ThemNut("Xử lý đăng ký", XuLy, KieuNut.Chinh);
        _nx = ThemNut("Ghi nhận xét", NhanXet);
        ThemNut("Xem chi tiết", Xem);
        ThemNut("Xuất CSV", () => Luoi.XuatCsv(FindForm()!, _luoi, "dang-ky.csv"));

        _loc.Items.AddRange(["Chờ", "Tất cả", "Đã duyệt", "Từ chối", "Yêu cầu chỉnh sửa", "Đã đóng"]);
        _loc.SelectedIndex = 0;
        _loc.SelectedIndexChanged += (_, _) => Tai();
        _tim = Kit.OTim("Tìm sinh viên, đề tài...");
        _tim.TextChanged += (_, _) => Luoi.Loc(_luoi, _tim.Text);
        var thanh = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 40, WrapContents = false, BackColor = Mau.Nen, Padding = new Padding(0, 4, 0, 0) };
        thanh.Controls.Add(new Label { Text = "Trạng thái", AutoSize = true, ForeColor = Mau.Phu, Padding = new Padding(0, 6, 8, 0) });
        thanh.Controls.Add(_loc);
        thanh.Controls.Add(_tim);
        var vien = new Panel { Dock = DockStyle.Fill, BackColor = Mau.Trang, Padding = new Padding(1) };
        vien.Controls.Add(_luoi);
        _luoi.SelectionChanged += (_, _) => CapNhat();
        _luoi.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0 && _duyet.Nut.Enabled) XuLy(); else if (e.RowIndex >= 0) Xem(); };
        Than.Controls.Add(vien);
        Than.Controls.Add(thanh);
    }

    public override void Tai()
    {
        var tt = _loc.SelectedItem?.ToString();
        if (tt == "Tất cả") tt = null;
        var gv = _truong ? null : Phien.Toi.MaGiangVien;
        Chay(() => Luoi.Gan(_luoi, Phien.Goi.DangKy(BoLoc.HienTai.Ma, null, gv, tt),
            new Cot("MaDangKy", "Mã", 80),
            new Cot("HoTenSV", "Sinh viên", 170),
            new Cot("MaLop", "Lớp", 110),
            new Cot("TenDeTai", "Đề tài", 280, true),
            new Cot("NguonDeXuat", "Nguồn", 110),
            new Cot("TenGVHD", "GVHD", 150),
            new Cot("TrangThaiDuyet", "Trạng thái", 150),
            new Cot("NgayDangKy", "Ngày đăng ký", 140),
            new Cot("LanDangKy", "Lần", 50)));
        if (_tim.TextLength > 0) Luoi.Loc(_luoi, _tim.Text);
        CapNhat();
    }

    void CapNhat()
    {
        var row = Luoi.Dong(_luoi);
        var cho = row?.Chuoi("TrangThaiDuyet") == "Chờ";
        string? ly = row is null ? "Chọn một đăng ký." : cho ? null : "Chỉ xử lý đăng ký đang Chờ.";
        if (ly is null && row is not null && !_truong && row.Chuoi("NguonDeXuat") != "Sinh viên")
            ly = null;
        _duyet.Dat(row is not null && cho, ly);

        var laGvhd = row is not null && row.Chuoi("MaGVHD") == Phien.Toi.MaGiangVien;
        _nx.Dat(laGvhd, laGvhd ? null : "Chỉ GVHD của đề tài được ghi nhận xét.");
    }

    void XuLy()
    {
        var row = Luoi.Dong(_luoi);
        if (row is null || row.Chuoi("TrangThaiDuyet") != "Chờ") return;
        var nguonSv = row.Chuoi("NguonDeXuat") == "Sinh viên";
        var muc = _truong || nguonSv
            ? Muc.CoDinh("Đã duyệt", "Từ chối", "Yêu cầu chỉnh sửa")
            : Muc.CoDinh("Yêu cầu chỉnh sửa");
        var ghi = _truong || nguonSv
            ? "Từ chối hoặc yêu cầu chỉnh sửa thì phải nhập lý do. Đã duyệt sẽ giao các công việc của đợt cho sinh viên."
            : "Đề tài do giảng viên đưa ra: bạn chỉ được yêu cầu sinh viên chỉnh sửa. Trưởng bộ môn duyệt hoặc từ chối.";
        var ok = HopThoai.Mo(FindForm()!, "Xử lý " + row.Chuoi("MaDangKy"),
        [
            new ONhap { Khoa = "ghi", Nhan = $"{row.Chuoi("HoTenSV")} — {row.Chuoi("TenDeTai")}\n{ghi}", Kieu = KieuO.GhiChu },
            new ONhap { Khoa = "kq", Nhan = "Kết quả", Kieu = KieuO.Chon, BatBuoc = true, Muc = muc, GiaTri = muc[0].GiaTri },
            new ONhap { Khoa = "nx", Nhan = "Lý do hoặc nhận xét", Kieu = KieuO.NhieuDong, Dong = 4 }
        ], d =>
        {
            var kq = d.Ma("kq");
            var nx = d.Opt("nx");
            if (kq is "Từ chối" or "Yêu cầu chỉnh sửa" && string.IsNullOrWhiteSpace(nx))
                return "Vui lòng nhập lý do khi từ chối hoặc yêu cầu chỉnh sửa.";
            Phien.Goi.DangKyDuyet(row.Chuoi("MaDangKy"), kq, nx);
            return null;
        });
        if (ok) { Bao("Đã cập nhật đăng ký. Sinh viên nhận thông báo.", true); Tai(); }
    }

    void NhanXet()
    {
        var row = Luoi.Dong(_luoi);
        if (row is null) return;
        var ok = HopThoai.Mo(FindForm()!, "Nhận xét đăng ký",
        [
            new ONhap { Khoa = "nx", Nhan = "Nhận xét của GVHD", Kieu = KieuO.NhieuDong, BatBuoc = true, GiaTri = row.Chuoi("NhanXetGVHD"), Dong = 5 }
        ], d =>
        {
            Phien.Goi.DangKyNhanXet(row.Chuoi("MaDangKy"), d.Chuoi("nx"));
            return null;
        });
        if (ok) { Bao("Đã lưu nhận xét.", true); Tai(); }
    }

    void Xem()
    {
        var row = Luoi.Dong(_luoi);
        if (row is null) return;
        HopThoai.Xem(FindForm()!, row.Chuoi("MaDangKy"),
            $"Sinh viên: {row.Chuoi("HoTenSV")} ({row.Chuoi("MaSinhVien")})\nĐề tài: {row.Chuoi("TenDeTai")}\nNguồn: {row.Chuoi("NguonDeXuat")}\nGVHD: {row.Chuoi("TenGVHD")}\nTrạng thái: {row.Chuoi("TrangThaiDuyet")}\nNgười duyệt: {row.Chuoi("TenNguoiDuyet")}\nLý do: {row.Chuoi("LyDoTuChoi")}\nNhận xét GVHD: {row.Chuoi("NhanXetGVHD")}");
    }
}
