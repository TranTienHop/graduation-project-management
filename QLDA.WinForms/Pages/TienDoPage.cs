namespace QLDA.WinForms;

sealed class TienDoPage : Trang
{
    readonly bool _sinhVien;
    readonly DataGridView _luoi = Luoi.Tao();
    readonly TextBox _tim;
    readonly CheckBox _chua;
    NutBam _nop = null!;
    NutBam _nx = null!;
    string? _maDk;

    public TienDoPage(bool sinhVien)
    {
        _sinhVien = sinhVien;
        DatTieuDe(sinhVien ? "Tiến độ" : "Tiến độ và nhận xét",
            sinhVien
                ? "Nộp báo cáo cho từng công việc của đăng ký đã duyệt. GVHD nhận xét Đạt hoặc yêu cầu chỉnh sửa."
                : "Báo cáo mới nằm trên cùng. Nhận xét Đạt và 100% thì công việc chuyển Hoàn thành.");
        if (sinhVien) _nop = ThemNut("Nộp báo cáo", Nop, KieuNut.Chinh);
        else _nx = ThemNut("Nhận xét", NhanXet, KieuNut.Chinh);
        ThemNut("Xem nội dung", Xem);
        ThemNut("Xuất CSV", () => Luoi.XuatCsv(FindForm()!, _luoi, "tien-do.csv"));

        _tim = Kit.OTim(sinhVien ? "Tìm công việc..." : "Tìm sinh viên, công việc...");
        _tim.TextChanged += (_, _) => Luoi.Loc(_luoi, _tim.Text);
        _chua = new CheckBox { Text = "Chỉ báo cáo chưa nhận xét", AutoSize = true, Checked = !sinhVien, Font = Mau.ChuThuong, Margin = new Padding(16, 6, 0, 0) };
        _chua.CheckedChanged += (_, _) => Tai();
        var thanh = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 40, WrapContents = false, BackColor = Mau.Nen };
        thanh.Controls.Add(_tim);
        if (!sinhVien) thanh.Controls.Add(_chua);
        var vien = new Panel { Dock = DockStyle.Fill, BackColor = Mau.Trang, Padding = new Padding(1) };
        vien.Controls.Add(_luoi);
        _luoi.SelectionChanged += (_, _) => CapNhat();
        _luoi.CellDoubleClick += (_, e) =>
        {
            if (e.RowIndex < 0) return;
            if (sinhVien && _nop.Nut.Enabled) Nop();
            else if (!sinhVien && _nx.Nut.Enabled) NhanXet();
            else Xem();
        };
        Than.Controls.Add(vien);
        Than.Controls.Add(thanh);
    }

    public override void Tai()
    {
        var dot = BoLoc.HienTai.Ma;
        if (_sinhVien)
        {
            var hien = Phien.Goi.DangKyHienTai(Phien.Toi.MaSinhVien!, dot);
            _maDk = hien?.Rows[0].Chuoi("TrangThaiDuyet") == "Đã duyệt" ? hien.Rows[0].Chuoi("MaDangKy") : null;
            if (_maDk is null)
            {
                Luoi.Gan(_luoi, Phien.Goi.CongViecDangKy(""));
                BaoTin("Chưa có đăng ký đã duyệt trong đợt đang chọn, nên chưa có công việc để báo cáo.");
            }
            else
            {
                Chay(() => Luoi.Gan(_luoi, Phien.Goi.CongViecDangKy(_maDk),
                    new Cot("TenCongViec", "Công việc", 280, true),
                    new Cot("NgayBatDau", "Bắt đầu", 110),
                    new Cot("HanNopBaoCao", "Hạn báo cáo", 120),
                    new Cot("TrangThai", "Trạng thái", 120),
                    new Cot("PhanTramMoiNhat", "% mới nhất", 110),
                    new Cot("SoLanBaoCao", "Số lần", 80),
                    new Cot("QuaHan", "Quá hạn", 90)));
            }
        }
        else
        {
            Chay(() => Luoi.Gan(_luoi, Phien.Goi.TienDo(dot, Phien.Toi.MaGiangVien, null, _chua.Checked),
                new Cot("HoTenSV", "Sinh viên", 160),
                new Cot("TenDeTai", "Đề tài", 240, true),
                new Cot("TenCongViec", "Công việc", 180),
                new Cot("LanBaoCao", "Lần", 50),
                new Cot("PhanTramTienDo", "%", 60),
                new Cot("NgayNop", "Ngày nộp", 140),
                new Cot("NopMuon", "Nộp muộn", 90),
                new Cot("TrangThaiDuyetBC", "Nhận xét", 150),
                new Cot("DaNhanXet", "Đã nhận xét", 110)));
        }
        if (_tim.TextLength > 0) Luoi.Loc(_luoi, _tim.Text);
        CapNhat();
    }

    void CapNhat()
    {
        var co = Luoi.Dong(_luoi) is not null;
        if (_sinhVien) _nop.Dat(_maDk is not null && co, _maDk is null ? "Cần đăng ký đã duyệt." : co ? null : "Chọn một công việc.");
        else _nx.Dat(co, co ? null : "Chọn một báo cáo.");
    }

    void Nop()
    {
        var row = Luoi.Dong(_luoi);
        if (row is null || _maDk is null) return;
        var ok = HopThoai.Mo(FindForm()!, "Nộp báo cáo — " + row.Chuoi("TenCongViec"),
        [
            new ONhap { Khoa = "pt", Nhan = "Phần trăm hoàn thành", Kieu = KieuO.SoNguyen, BatBuoc = true, Min = 0, Max = 100, GiaTri = row.So("PhanTramMoiNhat") },
            new ONhap { Khoa = "nd", Nhan = "Nội dung báo cáo", Kieu = KieuO.NhieuDong, BatBuoc = true, Dong = 5 },
            new ONhap { Khoa = "file", Nhan = "Tệp đính kèm (không bắt buộc)", Kieu = KieuO.Tep }
        ], d =>
        {
            Phien.Goi.TienDoNop(_maDk, row.Chuoi("MaCongViec"), d.So("pt"), d.Chuoi("nd"), d.Opt("file"));
            return null;
        });
        if (ok) { Bao("Đã nộp báo cáo. GVHD nhận thông báo.", true); Tai(); }
    }

    void NhanXet()
    {
        var row = Luoi.Dong(_luoi);
        if (row is null) return;
        var ok = HopThoai.Mo(FindForm()!, "Nhận xét báo cáo",
        [
            new ONhap { Khoa = "ghi", Nhan = $"{row.Chuoi("HoTenSV")} — {row.Chuoi("TenCongViec")}, lần {row.Chuoi("LanBaoCao")}, {row.Chuoi("PhanTramTienDo")}%\n{row.Chuoi("NoiDung")}", Kieu = KieuO.GhiChu },
            new ONhap { Khoa = "kq", Nhan = "Kết quả", Kieu = KieuO.Chon, BatBuoc = true, Muc = Muc.CoDinh("Đạt", "Yêu cầu chỉnh sửa"), GiaTri = "Đạt" },
            new ONhap { Khoa = "nx", Nhan = "Nhận xét", Kieu = KieuO.NhieuDong, BatBuoc = true, Dong = 4 }
        ], d =>
        {
            Phien.Goi.TienDoNhanXet(row.Chuoi("MaTienDo"), d.Chuoi("nx"), d.Ma("kq"));
            return null;
        });
        if (ok) { Bao("Đã gửi nhận xét cho sinh viên.", true); Tai(); }
    }

    void Xem()
    {
        var row = Luoi.Dong(_luoi);
        if (row is null) return;
        if (_sinhVien)
        {
            HopThoai.Xem(FindForm()!, row.Chuoi("TenCongViec"),
                $"Trạng thái: {row.Chuoi("TrangThai")}\nHạn: {row.Ngay("HanNopBaoCao"):dd/MM/yyyy}\nSố lần báo cáo: {row.Chuoi("SoLanBaoCao")}\n% mới nhất: {row.Chuoi("PhanTramMoiNhat")}");
            return;
        }
        HopThoai.Xem(FindForm()!, row.Chuoi("TenCongViec"),
            $"{row.Chuoi("HoTenSV")}\n{row.Chuoi("NoiDung")}\n\nTệp: {row.Chuoi("FileDinhKem")}\nNhận xét: {row.Chuoi("NhanXet")}");
    }
}
