namespace QLDA.WinForms;

sealed class DanhMucPage : Trang
{
    readonly TabControl _tab = new() { Dock = DockStyle.Fill };

    public DanhMucPage()
    {
        DatTieuDe("Danh mục");
        ThemTab("Lớp", Phien.Goi.Lop, LuuLop, "LOP", "MaLop",
            new Cot("MaLop", "Mã lớp", 150), new Cot("TenLop", "Tên lớp", 280, true), new Cot("HeDaoTao", "Hệ đào tạo", 140));
        ThemTab("Bộ môn", Phien.Goi.BoMon, LuuBoMon, "BOMON", "MaBoMon",
            new Cot("MaBoMon", "Mã", 120), new Cot("TenBoMon", "Tên bộ môn", 280, true), new Cot("VanPhong", "Văn phòng", 220));
        ThemTab("Học phần", Phien.Goi.HocPhan, LuuHocPhan, "HOCPHAN", "MaHocPhan",
            new Cot("MaHocPhan", "Mã", 120), new Cot("TenHocPhan", "Tên học phần", 320, true), new Cot("SoTinChi", "Tín chỉ", 80));
        ThemTab("Sinh viên", Phien.Goi.SinhVien, LuuSinhVien, "SINHVIEN", "MaSinhVien",
            new Cot("MaSinhVien", "Mã", 120), new Cot("HoTen", "Họ tên", 200, true), new Cot("GioiTinh", "Giới tính", 80),
            new Cot("NgaySinh", "Ngày sinh", 110), new Cot("Email", "Email", 200), new Cot("MaLop", "Lớp", 150), new Cot("CoTaiKhoan", "Có tài khoản", 110));
        ThemTab("Giảng viên", Phien.Goi.GiangVien, LuuGiangVien, "GIANGVIEN", "MaGiangVien",
            new Cot("MaGiangVien", "Mã", 80), new Cot("HoTen", "Họ tên", 180, true), new Cot("HocVi", "Học vị", 90),
            new Cot("Email", "Email", 180), new Cot("HanMucHuongDan", "Hạn mức", 80), new Cot("TenBoMon", "Bộ môn", 160), new Cot("CoTaiKhoan", "Có tài khoản", 110));
        _tab.SelectedIndexChanged += (_, _) =>
        {
            if (_tab.SelectedTab?.Tag is Action nap) nap();
        };
        Than.Controls.Add(_tab);
    }

    public override void Tai()
    {
        // Chỉ nạp tab đang hiện; các tab khác nạp khi người dùng chuyển sang.
        if (_tab.SelectedTab?.Tag is Action napDangChon)
            napDangChon();
        else
        {
            foreach (TabPage page in _tab.TabPages)
                if (page.Tag is Action nap) { nap(); break; }
        }
    }

    void ThemTab(string ten, Func<DataTable> nguon, Func<DataRow?, bool> luu, string bang, string cotMa, params Cot[] cot)
    {
        var luoi = Luoi.Tao();
        var tim = Kit.OTim("Tìm trong " + ten.ToLower() + "...");
        tim.TextChanged += (_, _) => Luoi.Loc(luoi, tim.Text);
        void Nap()
        {
            var tu = tim.Text;
            Luoi.Gan(luoi, nguon(), cot);
            if (tu.Length > 0) { tim.Text = tu; Luoi.Loc(luoi, tu); }
        }
        var page = new TabPage(ten) { BackColor = Mau.Nen, Padding = new Padding(8), Tag = (Action)Nap };
        var thanh = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 48, WrapContents = false, BackColor = Mau.Nen };
        var them = Kit.Nut("Thêm", KieuNut.Chinh);
        var sua = Kit.Nut("Sửa", KieuNut.Phu);
        var xoa = Kit.Nut("Xóa", KieuNut.Nguy);
        var xuat = Kit.Nut("Xuất CSV", KieuNut.Phu);
        them.Click += (_, _) => { if (luu(null)) { Nap(); Bao("Đã lưu " + ten.ToLower() + ".", true); } };
        sua.Click += (_, _) => { if (Luoi.Dong(luoi) is { } r && luu(r)) { Nap(); Bao("Đã lưu " + ten.ToLower() + ".", true); } };
        xoa.Click += (_, _) =>
        {
            var r = Luoi.Dong(luoi);
            if (r is null) return;
            var canh = bang is "SINHVIEN" or "GIANGVIEN" ? " Tài khoản gắn với người này cũng bị xóa." : "";
            if (!HopThoai.Hoi(FindForm()!, "Xóa " + r.Chuoi(cotMa) + "?" + canh)) return;
            if (!Chay(() => Phien.Goi.DanhMucXoa(bang, r.Chuoi(cotMa)))) return;
            Nap();
            Bao("Đã xóa.", true);
        };
        xuat.Click += (_, _) => Luoi.XuatCsv(FindForm()!, luoi, ten + ".csv");
        luoi.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0 && Luoi.Dong(luoi) is { } r && luu(r)) { Nap(); Bao("Đã lưu " + ten.ToLower() + ".", true); } };
        thanh.Controls.AddRange([them, sua, xoa, xuat, tim]);
        var vien = new Panel { Dock = DockStyle.Fill, BackColor = Mau.Trang, Padding = new Padding(1) };
        vien.Controls.Add(luoi);
        page.Controls.Add(vien);
        page.Controls.Add(thanh);
        _tab.TabPages.Add(page);
    }

    bool LuuLop(DataRow? row) =>
        HopThoai.Mo(FindForm()!, row is null ? "Thêm lớp" : "Sửa lớp",
        [
            new ONhap { Khoa = "ma", Nhan = "Mã lớp", Kieu = KieuO.Chu, BatBuoc = true, ChiDoc = row is not null, GiaTri = row?.Chuoi("MaLop") },
            new ONhap { Khoa = "ten", Nhan = "Tên lớp", Kieu = KieuO.Chu, BatBuoc = true, GiaTri = row?.Chuoi("TenLop") },
            new ONhap { Khoa = "he", Nhan = "Hệ đào tạo", Kieu = KieuO.Chu, GiaTri = row?.Chuoi("HeDaoTao") is { Length: > 0 } h ? h : "Chính quy" }
        ], d => { Phien.Goi.LopLuu(d.Chuoi("ma"), d.Chuoi("ten"), d.Chuoi("he")); return null; });

    bool LuuBoMon(DataRow? row) => HopThoai.Mo(FindForm()!, row is null ? "Thêm bộ môn" : "Sửa bộ môn",
    [
        new ONhap { Khoa = "ma", Nhan = "Mã", Kieu = KieuO.Chu, BatBuoc = true, ChiDoc = row is not null, GiaTri = row?.Chuoi("MaBoMon") },
        new ONhap { Khoa = "ten", Nhan = "Tên bộ môn", Kieu = KieuO.Chu, BatBuoc = true, GiaTri = row?.Chuoi("TenBoMon") },
        new ONhap { Khoa = "vp", Nhan = "Văn phòng", Kieu = KieuO.Chu, GiaTri = row?.Chuoi("VanPhong") }
    ], d => { Phien.Goi.BoMonLuu(d.Chuoi("ma"), d.Chuoi("ten"), d.Opt("vp")); return null; });

    bool LuuHocPhan(DataRow? row) => HopThoai.Mo(FindForm()!, row is null ? "Thêm học phần" : "Sửa học phần",
    [
        new ONhap { Khoa = "ma", Nhan = "Mã học phần", Kieu = KieuO.Chu, BatBuoc = true, ChiDoc = row is not null, GiaTri = row?.Chuoi("MaHocPhan") },
        new ONhap { Khoa = "ten", Nhan = "Tên học phần", Kieu = KieuO.Chu, BatBuoc = true, GiaTri = row?.Chuoi("TenHocPhan") },
        new ONhap { Khoa = "tc", Nhan = "Số tín chỉ", Kieu = KieuO.SoNguyen, BatBuoc = true, Min = 1, Max = 30, GiaTri = row is null ? 10 : row.So("SoTinChi") }
    ], d => { Phien.Goi.HocPhanLuu(d.Chuoi("ma"), d.Chuoi("ten"), d.So("tc")); return null; });

    bool LuuSinhVien(DataRow? row) => HopThoai.Mo(FindForm()!, row is null ? "Thêm sinh viên" : "Sửa sinh viên",
    [
        new ONhap { Khoa = "ma", Nhan = "Mã sinh viên", Kieu = KieuO.Chu, BatBuoc = true, ChiDoc = row is not null, GiaTri = row?.Chuoi("MaSinhVien") },
        new ONhap { Khoa = "ten", Nhan = "Họ tên", Kieu = KieuO.Chu, BatBuoc = true, GiaTri = row?.Chuoi("HoTen") },
        new ONhap { Khoa = "gt", Nhan = "Giới tính", Kieu = KieuO.Chon, BatBuoc = true, Muc = Muc.CoDinh("Nam", "Nữ"), GiaTri = row?.Chuoi("GioiTinh") is { Length: > 0 } g ? g : "Nam" },
        new ONhap { Khoa = "ns", Nhan = "Ngày sinh", Kieu = KieuO.Ngay, BatBuoc = true, GiaTri = row?.Ngay("NgaySinh") ?? new DateTime(2004, 1, 1) },
        new ONhap { Khoa = "email", Nhan = "Email", Kieu = KieuO.Chu, BatBuoc = true, GiaTri = row?.Chuoi("Email") },
        new ONhap { Khoa = "sdt", Nhan = "Số điện thoại", Kieu = KieuO.Chu, GiaTri = row?.Chuoi("SoDienThoai") },
        new ONhap { Khoa = "dc", Nhan = "Địa chỉ", Kieu = KieuO.Chu, GiaTri = row?.Chuoi("DiaChi") },
        new ONhap { Khoa = "lop", Nhan = "Lớp", Kieu = KieuO.Chon, BatBuoc = true, Muc = Muc.Tu(Phien.Goi.Lop(), "MaLop", "TenLop"), GiaTri = row?.Chuoi("MaLop") },
        new ONhap { Khoa = "tk", Nhan = "Tạo tài khoản (tên đăng nhập = mã SV, mật khẩu 123456) nếu chưa có", Kieu = KieuO.Check, GiaTri = row is null || !row.Bit("CoTaiKhoan") }
    ], d =>
    {
        Phien.Goi.SinhVienLuu(d.Chuoi("ma"), d.Chuoi("ten"), d.Ma("gt"), d.NgayBatBuoc("ns"), d.Chuoi("email"), d.Opt("sdt"), d.Opt("dc"), d.Ma("lop"), d.Bit("tk"));
        return null;
    });

    bool LuuGiangVien(DataRow? row) => HopThoai.Mo(FindForm()!, row is null ? "Thêm giảng viên" : "Sửa giảng viên",
    [
        new ONhap { Khoa = "ma", Nhan = "Mã giảng viên", Kieu = KieuO.Chu, BatBuoc = true, ChiDoc = row is not null, GiaTri = row?.Chuoi("MaGiangVien") },
        new ONhap { Khoa = "ten", Nhan = "Họ tên", Kieu = KieuO.Chu, BatBuoc = true, GiaTri = row?.Chuoi("HoTen") },
        new ONhap { Khoa = "gt", Nhan = "Giới tính", Kieu = KieuO.Chon, Muc = Muc.CoDinh("Nam", "Nữ"), GiaTri = row?.Chuoi("GioiTinh") },
        new ONhap { Khoa = "email", Nhan = "Email", Kieu = KieuO.Chu, BatBuoc = true, GiaTri = row?.Chuoi("Email") },
        new ONhap { Khoa = "sdt", Nhan = "Số điện thoại", Kieu = KieuO.Chu, GiaTri = row?.Chuoi("SoDienThoai") },
        new ONhap { Khoa = "hh", Nhan = "Học hàm", Kieu = KieuO.Chu, GiaTri = row?.Chuoi("HocHam") },
        new ONhap { Khoa = "hv", Nhan = "Học vị", Kieu = KieuO.Chu, GiaTri = row?.Chuoi("HocVi") },
        new ONhap { Khoa = "cm", Nhan = "Chuyên môn", Kieu = KieuO.Chu, GiaTri = row?.Chuoi("ChuyenMon") },
        new ONhap { Khoa = "hm", Nhan = "Hạn mức hướng dẫn", Kieu = KieuO.SoNguyen, BatBuoc = true, Min = 0, Max = 50, GiaTri = row is null ? 5 : row.So("HanMucHuongDan") },
        new ONhap { Khoa = "bm", Nhan = "Bộ môn", Kieu = KieuO.Chon, BatBuoc = true, Muc = Muc.Tu(Phien.Goi.BoMon(), "MaBoMon", "TenBoMon"), GiaTri = row?.Chuoi("MaBoMon") },
        new ONhap { Khoa = "tk", Nhan = "Tạo tài khoản (tên đăng nhập = mã GV, mật khẩu 123456) nếu chưa có", Kieu = KieuO.Check, GiaTri = row is null || !row.Bit("CoTaiKhoan") }
    ], d =>
    {
        Phien.Goi.GiangVienLuu(d.Chuoi("ma"), d.Chuoi("ten"), d.MaOpt("gt"), d.Chuoi("email"), d.Opt("sdt"), d.Opt("hh"), d.Opt("hv"), d.Opt("cm"), d.So("hm"), d.Ma("bm"), d.Bit("tk"));
        return null;
    });
}
