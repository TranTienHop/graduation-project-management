namespace QLDA.WinForms;

sealed class TaiKhoanPage : Trang
{
    readonly string _nhom; // "sv" | "gv"
    readonly DataGridView _tk = Luoi.Tao();
    readonly DataGridView _nk = Luoi.Tao();
    readonly TextBox _tim;
    readonly ComboBox? _khoa;

    public TaiKhoanPage(string nhom)
    {
        _nhom = nhom;
        var laSv = nhom == "sv";
        DatTieuDe(
            laSv ? "Tài khoản sinh viên" : "Tài khoản giảng viên",
            laSv
                ? "Tài khoản và nhật ký của sinh viên. Mật khẩu mới mặc định 123456."
                : "Tài khoản và nhật ký của giảng viên / trưởng bộ môn. Mật khẩu mới mặc định 123456.");
        ThemNut("Thêm tài khoản", () => Luu(null), KieuNut.Chinh);
        ThemNut("Sửa", () => { if (Luoi.Dong(_tk) is { } r) Luu(r); });
        ThemNut("Đặt lại mật khẩu", DatLai);
        ThemNut("Xuất CSV", () => Luoi.XuatCsv(FindForm()!, _tk, laSv ? "tai-khoan-sinh-vien.csv" : "tai-khoan-giang-vien.csv"));
        _tim = Kit.OTim(laSv ? "Tìm mã SV, họ tên..." : "Tìm mã GV, họ tên...");
        _tim.TextChanged += (_, _) => ApDungLoc();

        if (laSv)
        {
            _khoa = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = Mau.ChuThuong,
                Width = 120,
                Margin = new Padding(12, 0, 0, 0)
            };
            _khoa.SelectedIndexChanged += (_, _) => ApDungLoc();
        }

        var tab = new TabControl { Dock = DockStyle.Fill };
        var p1 = new TabPage("Tài khoản") { BackColor = Mau.Nen, Padding = new Padding(8) };
        var p2 = new TabPage("Nhật ký") { BackColor = Mau.Nen, Padding = new Padding(8) };
        var thanh = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 40,
            WrapContents = false,
            BackColor = Mau.Nen,
            Padding = new Padding(0, 4, 0, 0)
        };
        thanh.Controls.Add(_tim);
        if (_khoa is not null)
        {
            thanh.Controls.Add(new Label
            {
                Text = "Khóa",
                AutoSize = true,
                ForeColor = Mau.Phu,
                Padding = new Padding(12, 6, 6, 0)
            });
            thanh.Controls.Add(_khoa);
        }
        var v1 = new Panel { Dock = DockStyle.Fill, BackColor = Mau.Trang, Padding = new Padding(1) };
        v1.Controls.Add(_tk);
        p1.Controls.Add(v1);
        p1.Controls.Add(thanh);
        var v2 = new Panel { Dock = DockStyle.Fill, BackColor = Mau.Trang, Padding = new Padding(1) };
        v2.Controls.Add(_nk);
        p2.Controls.Add(v2);
        tab.TabPages.Add(p1);
        tab.TabPages.Add(p2);
        Than.Controls.Add(tab);
    }

    public override void Tai()
    {
        Chay(() =>
        {
            if (_nhom == "sv")
            {
                NapKhoa();
                Luoi.Gan(_tk, Phien.Goi.TaiKhoan("sv"),
                    new Cot("TenDangNhap", "Tên đăng nhập", 140),
                    new Cot("HoTen", "Họ tên", 200, true),
                    new Cot("VaiTro", "Vai trò", 110),
                    new Cot("TrangThai", "Trạng thái", 110),
                    new Cot("MaSinhVien", "Mã SV", 140),
                    new Cot("Khoa", "Khóa", 70),
                    new Cot("LanDangNhapCuoi", "Đăng nhập cuối", 150));
            }
            else
            {
                Luoi.Gan(_tk, Phien.Goi.TaiKhoan("gv"),
                    new Cot("TenDangNhap", "Tên đăng nhập", 120),
                    new Cot("HoTen", "Họ tên", 200, true),
                    new Cot("VaiTro", "Vai trò", 140),
                    new Cot("TrangThai", "Trạng thái", 110),
                    new Cot("MaGiangVien", "Mã GV", 100),
                    new Cot("LanDangNhapCuoi", "Đăng nhập cuối", 150));
            }

            Luoi.Gan(_nk, Phien.Goi.NhatKy(_nhom),
                new Cot("ThoiGian", "Thời gian", 150),
                new Cot("TenDangNhap", "Tài khoản", 140),
                new Cot("HanhDong", "Hành động", 180),
                new Cot("DoiTuong", "Đối tượng", 120),
                new Cot("ChiTiet", "Chi tiết", 280, true));
        });
        ApDungLoc();
    }

    void NapKhoa()
    {
        if (_khoa is null) return;
        var giu = _khoa.SelectedItem?.ToString();
        _khoa.Items.Clear();
        _khoa.Items.Add("Tất cả");
        foreach (DataRow r in Phien.Goi.CacKhoa().Rows)
        {
            var k = r.Chuoi("Khoa");
            if (k.Length > 0) _khoa.Items.Add(k);
        }
        if (giu is not null && _khoa.Items.Contains(giu))
            _khoa.SelectedItem = giu;
        else
            _khoa.SelectedIndex = 0;
    }

    void ApDungLoc()
    {
        if (_tk.DataSource is not DataView dv || dv.Table is null) return;

        var phan = new List<string>();
        var q = _tim.Text.Trim();
        if (q.Length > 0)
        {
            q = q.Replace("'", "''").Replace("[", "[[]").Replace("%", "[%]").Replace("*", "[*]");
            var or = new List<string>();
            foreach (DataColumn c in dv.Table.Columns)
            {
                var ten = c.ColumnName.Replace("]", "]]");
                or.Add($"Convert([{ten}], 'System.String') LIKE '%{q}%'");
            }
            phan.Add("(" + string.Join(" OR ", or) + ")");
        }

        if (_khoa?.SelectedItem is string khoa && khoa != "Tất cả" && khoa.Length > 0
            && dv.Table.Columns.Contains("Khoa"))
        {
            khoa = khoa.Replace("'", "''");
            phan.Add($"[Khoa] = '{khoa}'");
        }

        try { dv.RowFilter = string.Join(" AND ", phan); }
        catch { dv.RowFilter = ""; }
    }

    void Luu(DataRow? row)
    {
        var laToi = row?.Chuoi("TenDangNhap") == Phien.Toi.TenDangNhap;
        var laSv = _nhom == "sv";
        var vaiMac = row?.Chuoi("VaiTro");
        if (string.IsNullOrEmpty(vaiMac))
            vaiMac = laSv ? "Sinh viên" : "Giảng viên";

        var mucVai = laSv
            ? Muc.CoDinh("Sinh viên")
            : Muc.CoDinh("Giảng viên", "Trưởng bộ môn");

        var o = new List<ONhap>
        {
            new() { Khoa = "ten", Nhan = "Tên đăng nhập", Kieu = KieuO.Chu, BatBuoc = true, ChiDoc = row is not null, GiaTri = row?.Chuoi("TenDangNhap") },
            new() { Khoa = "mk", Nhan = row is null ? "Mật khẩu (để trống = 123456)" : "Mật khẩu mới (để trống = giữ nguyên)", Kieu = KieuO.MatKhau },
            new() { Khoa = "vt", Nhan = "Vai trò", Kieu = KieuO.Chon, BatBuoc = true, ChiDoc = laToi || laSv, Muc = mucVai, GiaTri = vaiMac },
            new() { Khoa = "tt", Nhan = "Trạng thái", Kieu = KieuO.Chon, BatBuoc = true, ChiDoc = laToi, Muc = Muc.CoDinh("Hoạt động", "Khóa"), GiaTri = row?.Chuoi("TrangThai") is { Length: > 0 } t ? t : "Hoạt động" }
        };
        if (laSv)
            o.Add(new ONhap { Khoa = "sv", Nhan = "Sinh viên", Kieu = KieuO.Chon, BatBuoc = true, Muc = Muc.Tu(Phien.Goi.SinhVien(), "MaSinhVien", "HoTen"), GiaTri = row?.Chuoi("MaSinhVien") });
        else
            o.Add(new ONhap { Khoa = "gv", Nhan = "Giảng viên", Kieu = KieuO.Chon, BatBuoc = true, Muc = Muc.Tu(Phien.Goi.GiangVien(), "MaGiangVien", "HoTen"), GiaTri = row?.Chuoi("MaGiangVien") });
        o.Add(new ONhap { Khoa = "hoten", Nhan = "Họ tên dự phòng", Kieu = KieuO.Chu, GiaTri = row?.Chuoi("HoTen") });

        var ok = HopThoai.Mo(FindForm()!, row is null ? "Thêm tài khoản" : "Sửa tài khoản", o, d =>
        {
            var vt = d.Ma("vt");
            var sv = laSv ? d.MaOpt("sv") : null;
            var gv = laSv ? null : d.MaOpt("gv");
            if (laSv && sv is null) return "Chọn sinh viên để gắn tài khoản.";
            if (!laSv && gv is null) return "Chọn giảng viên để gắn tài khoản.";
            Phien.Goi.TaiKhoanLuu(d.Chuoi("ten"), d.Opt("mk"), vt, d.Ma("tt"), sv, gv, d.Opt("hoten"));
            return null;
        });
        if (ok) { Bao("Đã lưu tài khoản.", true); Tai(); }
    }

    void DatLai()
    {
        var row = Luoi.Dong(_tk);
        if (row is null) { BaoTin("Chọn một tài khoản."); return; }
        var ok = HopThoai.Mo(FindForm()!, "Đặt lại mật khẩu",
        [
            new ONhap { Khoa = "ghi", Nhan = "Tài khoản " + row.Chuoi("TenDangNhap"), Kieu = KieuO.GhiChu },
            new ONhap { Khoa = "mk", Nhan = "Mật khẩu mới", Kieu = KieuO.Chu, BatBuoc = true, GiaTri = "123456" }
        ], d =>
        {
            if (d.Chuoi("mk").Length < 6) return "Mật khẩu mới phải có ít nhất 6 ký tự.";
            Phien.Goi.DatLaiMatKhau(row.Chuoi("TenDangNhap"), d.Chuoi("mk"));
            return null;
        });
        if (ok) Bao("Đã đặt lại mật khẩu.", true);
    }
}
