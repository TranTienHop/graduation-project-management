namespace QLDA.WinForms;

sealed class SanPhamPage : Trang
{
    readonly bool _sinhVien;
    readonly DataGridView _luoi = Luoi.Tao();
    readonly TextBox _tim;
    NutBam _nop = null!;
    NutBam _hopLe = null!;
    NutBam _khong = null!;
    string? _maDk;

    public SanPhamPage(bool sinhVien)
    {
        _sinhVien = sinhVien;
        DatTieuDe(sinhVien ? "Nộp sản phẩm" : "Sản phẩm",
            sinhVien
                ? "Nộp tệp hoặc liên kết cho đăng ký đã duyệt. Đúng hạn hay muộn được tính theo hạn của đợt."
                : "GVHD hoặc trưởng bộ môn xác nhận sản phẩm hợp lệ. Sản phẩm không hợp lệ không dùng để xếp lịch bảo vệ.");
        if (sinhVien) _nop = ThemNut("Nộp sản phẩm", Nop, KieuNut.Chinh);
        else
        {
            _hopLe = ThemNut("Hợp lệ", () => Kiem(true), KieuNut.Chinh);
            _khong = ThemNut("Không hợp lệ", () => Kiem(false), KieuNut.Nguy);
        }
        ThemNut("Xuất CSV", () => Luoi.XuatCsv(FindForm()!, _luoi, "san-pham.csv"));
        _tim = Kit.OTim("Tìm...");
        _tim.TextChanged += (_, _) => Luoi.Loc(_luoi, _tim.Text);
        var thanh = new Panel { Dock = DockStyle.Top, Height = 40, BackColor = Mau.Nen };
        _tim.Location = new Point(0, 4);
        thanh.Controls.Add(_tim);
        var vien = new Panel { Dock = DockStyle.Fill, BackColor = Mau.Trang, Padding = new Padding(1) };
        vien.Controls.Add(_luoi);
        _luoi.SelectionChanged += (_, _) => CapNhat();
        _luoi.CellDoubleClick += (_, e) =>
        {
            if (e.RowIndex < 0) return;
            var row = Luoi.Dong(_luoi);
            if (row is null) return;
            HopThoai.Xem(FindForm()!, "Sản phẩm", row.Chuoi("DuongDanFile"));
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
            if (_maDk is null) BaoTin("Chỉ nộp sản phẩm khi đăng ký trong đợt này đã được duyệt.");
            Chay(() => Luoi.Gan(_luoi, Phien.Goi.NopSanPham(dot, Phien.Toi.MaSinhVien, null),
                new Cot("NgayNop", "Ngày nộp", 140),
                new Cot("LoaiNop", "Loại", 100),
                new Cot("DuongDanFile", "Đường dẫn", 360, true),
                new Cot("TrangThaiNop", "Trạng thái", 120),
                new Cot("TenDeTai", "Đề tài", 240)));
        }
        else
        {
            var gv = Phien.Toi.LaTruongBoMon ? null : Phien.Toi.MaGiangVien;
            Chay(() => Luoi.Gan(_luoi, Phien.Goi.NopSanPham(dot, null, gv),
                new Cot("HoTenSV", "Sinh viên", 160),
                new Cot("TenDeTai", "Đề tài", 240, true),
                new Cot("LoaiNop", "Loại", 90),
                new Cot("DuongDanFile", "Đường dẫn", 280),
                new Cot("NgayNop", "Ngày nộp", 140),
                new Cot("TrangThaiNop", "Trạng thái", 120),
                new Cot("HanNopSanPham", "Hạn nộp", 110)));
        }
        if (_tim.TextLength > 0) Luoi.Loc(_luoi, _tim.Text);
        CapNhat();
    }

    void CapNhat()
    {
        var co = Luoi.Dong(_luoi) is not null;
        if (_sinhVien) _nop.Dat(_maDk is not null, _maDk is null ? "Cần đăng ký đã duyệt trong đợt đang chọn." : null);
        else
        {
            _hopLe.Dat(co, co ? null : "Chọn một lần nộp.");
            _khong.Dat(co, co ? null : "Chọn một lần nộp.");
        }
    }

    void Nop()
    {
        if (_maDk is null) return;
        var ok = HopThoai.Mo(FindForm()!, "Nộp sản phẩm",
        [
            new ONhap { Khoa = "loai", Nhan = "Hình thức", Kieu = KieuO.Chon, BatBuoc = true, Muc = Muc.CoDinh("Tệp", "Liên kết"), GiaTri = "Tệp" },
            new ONhap { Khoa = "dd", Nhan = "Đường dẫn tệp hoặc liên kết", Kieu = KieuO.Tep, BatBuoc = true }
        ], d =>
        {
            Phien.Goi.GhiNopSanPham(_maDk, d.Ma("loai"), d.Chuoi("dd"));
            return null;
        });
        if (ok) { Bao("Đã ghi nhận sản phẩm.", true); Tai(); }
    }

    void Kiem(bool hopLe)
    {
        var row = Luoi.Dong(_luoi);
        if (row is null) return;
        var cau = hopLe ? "Đánh dấu sản phẩm này là hợp lệ?" : "Đánh dấu sản phẩm này là không hợp lệ?";
        if (!HopThoai.Hoi(FindForm()!, cau)) return;
        if (Chay(() => Phien.Goi.KiemTraSanPham(row.Chuoi("MaNop"), hopLe), "Đã cập nhật trạng thái sản phẩm.")) Tai();
    }
}
