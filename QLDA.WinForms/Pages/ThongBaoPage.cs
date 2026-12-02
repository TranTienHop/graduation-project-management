namespace QLDA.WinForms;

sealed class ThongBaoPage : Trang
{
    readonly bool _duocSoan;
    readonly DataGridView _hop = Luoi.Tao();
    readonly DataGridView _gui = Luoi.Tao();
    readonly TextBox _noiDung = new()
    {
        Dock = DockStyle.Fill,
        Multiline = true,
        ReadOnly = true,
        ScrollBars = ScrollBars.Vertical,
        BorderStyle = BorderStyle.None,
        Font = Mau.ChuThuong,
        BackColor = Mau.Trang
    };

    public ThongBaoPage(bool duocSoan)
    {
        _duocSoan = duocSoan;
        DatTieuDe("Thông báo", duocSoan ? "Hộp thư của bạn và thông báo đã gửi." : "Thông báo gửi tới tài khoản đang đăng nhập.");
        ThemNut("Đánh dấu tất cả đã đọc", () => { if (Chay(() => Phien.Goi.DaDoc(null), "Đã đánh dấu tất cả là đã đọc.")) { Tai(); CuaSo.NapChuong?.Invoke(); } });
        if (duocSoan) ThemNut("Soạn thông báo", Soan, KieuNut.Chinh);

        var split = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, BackColor = Mau.Nen };
        split.RowStyles.Add(new RowStyle(SizeType.Percent, 58));
        split.RowStyles.Add(new RowStyle(SizeType.Percent, 42));
        _hop.SelectionChanged += (_, _) => HienNoiDung();
        _hop.CellFormatting += ToDamChuaDoc;
        var vien = new Panel { Dock = DockStyle.Fill, BackColor = Mau.Trang, Padding = new Padding(12) };
        vien.Controls.Add(_noiDung);
        if (duocSoan)
        {
            var tab = new TabControl { Dock = DockStyle.Fill };
            var p1 = new TabPage("Hộp thư") { BackColor = Mau.Nen };
            var p2 = new TabPage("Đã gửi") { BackColor = Mau.Nen };
            p1.Controls.Add(LuoiVien(_hop));
            p2.Controls.Add(LuoiVien(_gui));
            tab.TabPages.Add(p1);
            tab.TabPages.Add(p2);
            split.Controls.Add(tab, 0, 0);
        }
        else split.Controls.Add(LuoiVien(_hop), 0, 0);
        var duoi = new Panel { Dock = DockStyle.Fill, BackColor = Mau.Nen };
        duoi.Controls.Add(vien);
        duoi.Controls.Add(new Label { Text = "Nội dung", Dock = DockStyle.Top, Height = 28, Font = Mau.ChuDam, TextAlign = ContentAlignment.BottomLeft });
        split.Controls.Add(duoi, 0, 1);
        Than.Controls.Add(split);
    }

    static Panel LuoiVien(DataGridView g)
    {
        var p = new Panel { Dock = DockStyle.Fill, Padding = new Padding(1), BackColor = Mau.Trang };
        g.Dock = DockStyle.Fill;
        p.Controls.Add(g);
        return p;
    }

    public override void Tai()
    {
        Chay(() =>
        {
            Luoi.Gan(_hop, Phien.Goi.ThongBaoCuaToi(),
                new Cot("NgayGui", "Ngày gửi", 120),
                new Cot("LoaiThongBao", "Loại", 100),
                new Cot("TieuDe", "Tiêu đề", 320, true),
                new Cot("TenNguoiGui", "Người gửi", 160),
                new Cot("DaDoc", "Đã đọc", 80));
            if (_duocSoan)
                Luoi.Gan(_gui, Phien.Goi.ThongBaoDaGui(),
                    new Cot("NgayGui", "Ngày gửi", 120),
                    new Cot("LoaiThongBao", "Loại", 100),
                    new Cot("TieuDe", "Tiêu đề", 320, true),
                    new Cot("SoNguoiNhan", "Người nhận", 110),
                    new Cot("SoDaDoc", "Đã đọc", 80));
        });
        HienNoiDung();
    }

    void HienNoiDung()
    {
        var row = Luoi.Dong(_hop);
        if (row is null) { _noiDung.Text = "Chọn một thông báo để đọc."; return; }
        _noiDung.Text = row.Chuoi("TieuDe") + "\r\n" + row.Ngay("NgayGui")?.ToString("dd/MM/yyyy") + "  ·  " + row.Chuoi("TenNguoiGui") + "\r\n\r\n" + row.Chuoi("NoiDung");
        if (!row.Bit("DaDoc"))
        {
            Chay(() => Phien.Goi.DaDoc(row.Chuoi("MaThongBao")));
            row["DaDoc"] = true;
            CuaSo.NapChuong?.Invoke();
        }
    }

    void ToDamChuaDoc(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0) return;
        if (_hop.Rows[e.RowIndex].DataBoundItem is not DataRowView v) return;
        if (!v.Row.Bit("DaDoc")) e.CellStyle.Font = Mau.ChuDam;
    }

    void Soan()
    {
        var dot = Muc.Tu(Phien.Goi.CacDot(), "MaDot", "TenDot");
        dot.Insert(0, new MucChon(null, "Không giới hạn theo đợt"));
        var ok = HopThoai.Mo(FindForm()!, "Soạn thông báo",
        [
            new ONhap { Khoa = "td", Nhan = "Tiêu đề", Kieu = KieuO.Chu, BatBuoc = true },
            new ONhap { Khoa = "nd", Nhan = "Nội dung", Kieu = KieuO.NhieuDong, BatBuoc = true, Dong = 6 },
            new ONhap { Khoa = "loai", Nhan = "Loại", Kieu = KieuO.Chon, BatBuoc = true, Muc = Muc.CoDinh("Chung", "Đăng ký", "Tiến độ", "Bảo vệ", "Kết quả"), GiaTri = "Chung" },
            new ONhap { Khoa = "dt", Nhan = "Gửi tới", Kieu = KieuO.Chon, BatBuoc = true, Muc = Muc.CoDinh("Tất cả", "Sinh viên", "Giảng viên"), GiaTri = "Tất cả" },
            new ONhap { Khoa = "dot", Nhan = "Giới hạn sinh viên theo đợt", Kieu = KieuO.Chon, Muc = dot, GiaTri = BoLoc.HienTai.Ma },
            new ONhap { Khoa = "ghi", Nhan = "Giới hạn đợt chỉ áp dụng khi người nhận là sinh viên. Giảng viên vẫn nhận nếu được chọn.", Kieu = KieuO.GhiChu }
        ], d =>
        {
            Phien.Goi.GuiThongBao(d.Chuoi("td"), d.Chuoi("nd"), d.Ma("loai"), d.Ma("dt"), d.MaOpt("dot"));
            return null;
        });
        if (ok) { Bao("Đã gửi thông báo.", true); Tai(); CuaSo.NapChuong?.Invoke(); }
    }
}
