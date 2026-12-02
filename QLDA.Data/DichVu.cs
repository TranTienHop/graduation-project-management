using System.Data;

namespace QLDA.Data;

public sealed class DichVu
{
    readonly CoSoDuLieu _db;
    public DichVu(CoSoDuLieu db) => _db = db;

    string Toi => _db.TenDangNhap ?? throw new LoiUngDung("Phiên đăng nhập đã kết thúc.");

    DataTable Tv(string sql, params Microsoft.Data.SqlClient.SqlParameter[] ps) =>
        Lay(_db.ThucThi(sql, CommandType.Text, 120, ps));

    DataTable Sp(string ten, params Microsoft.Data.SqlClient.SqlParameter[] ps) =>
        Lay(_db.ThucThi(ten, CommandType.StoredProcedure, 120, ps));

    DataSet SpNhieu(string ten, params Microsoft.Data.SqlClient.SqlParameter[] ps) =>
        _db.ThucThi(ten, CommandType.StoredProcedure, 120, ps);

    static DataTable Lay(DataSet ds) => ds.Tables.Count == 0 ? new DataTable() : ds.Tables[0].Copy();

    static string S(DataRow r, string c) => r[c] == DBNull.Value ? "" : Convert.ToString(r[c]) ?? "";
    static string? Sn(DataRow r, string c) => r[c] == DBNull.Value ? null : Convert.ToString(r[c]);

    public NguoiDung DangNhap(string ten, string matKhau)
    {
        var t = Sp("sp_DangNhap", P.Vc("@TenDangNhap", ten.Trim(), 50), P.Nv("@MatKhau", matKhau));
        if (t.Rows.Count == 0) throw new LoiUngDung("Không nhận được thông tin tài khoản.");
        var r = t.Rows[0];
        return new NguoiDung
        {
            TenDangNhap = S(r, "TenDangNhap"),
            VaiTro = S(r, "VaiTro"),
            MaSinhVien = Sn(r, "MaSinhVien"),
            MaGiangVien = Sn(r, "MaGiangVien"),
            HoTen = S(r, "HoTen"),
            Email = Sn(r, "Email")
        };
    }

    public void DoiMatKhau(string cu, string moi) =>
        Sp("sp_DoiMatKhau", P.Vc("@TenDangNhap", Toi, 50), P.Nv("@MatKhauCu", cu), P.Nv("@MatKhauMoi", moi));

    public (DataTable The, DataTable Viec) TrangChu()
    {
        var ds = SpNhieu("sp_TrangChu", P.Vc("@TenDangNhap", Toi, 50));
        var the = ds.Tables.Count > 0 ? ds.Tables[0].Copy() : new DataTable();
        var viec = ds.Tables.Count > 1 ? ds.Tables[1].Copy() : new DataTable();
        return (the, viec);
    }

    public int SoThongBaoChuaDoc()
    {
        var t = Tv("SELECT COUNT(*) AS N FROM CHITIETTB WHERE MaNguoiNhan = @u AND DaDoc = 0", P.Vc("@u", Toi, 50));
        return t.Rows.Count == 0 ? 0 : Convert.ToInt32(t.Rows[0]["N"]);
    }

    public DataTable CacDot() => Tv("""
        SELECT MaDot, MaHocPhan, TenDot, TrangThaiDot, DaCongBo, NgayMoDK, NgayDongDK, NamHoc, HocKi
        FROM vw_DotDoAn
        ORDER BY NamHoc DESC, HocKi DESC
        """);

    public DataTable DeTai(string? maDot, string? maGv) => Tv("""
        SELECT MaDeTai, TenDeTai, MoTa, LoaiDeTai, TrangThai, MaDot, TenDot,
               MaGiangVien, TenGiangVien, NguonDeXuat, HoTenSVDeXuat,
               MaSinhVienDangKy, HoTenSVDangKy, TrangThaiDangKy
        FROM vw_DeTai
        WHERE (@dot IS NULL OR MaDot = @dot) AND (@gv IS NULL OR MaGiangVien = @gv)
        ORDER BY TenDeTai
        """, P.Vc("@dot", maDot, 20), P.Vc("@gv", maGv, 20));

    public DataTable DangKy(string? maDot, string? maSv, string? maGv, string? trangThai) => Tv("""
        SELECT MaDangKy, LanDangKy, NgayDangKy, TrangThaiDuyet, MaSinhVien, HoTenSV, MaLop,
               MaDeTai, TenDeTai, LoaiDeTai, NguonDeXuat, MaGVHD, TenGVHD, MaDot, TenDot,
               LyDoDong, NhanXetGVHD, NgayDuyet, TenNguoiDuyet, LyDoTuChoi, DuDieuKienBV, NgayXacNhan
        FROM vw_DangKyDeTai
        WHERE (@dot IS NULL OR MaDot = @dot)
          AND (@sv IS NULL OR MaSinhVien = @sv)
          AND (@gv IS NULL OR MaGVHD = @gv)
          AND (@tt IS NULL OR TrangThaiDuyet = @tt)
        ORDER BY NgayDangKy DESC
        """, P.Vc("@dot", maDot, 20), P.Vc("@sv", maSv, 20), P.Vc("@gv", maGv, 20), P.Nv("@tt", trangThai));

    public DataTable? DangKyHienTai(string maSv, string? maDot)
    {
        var t = Tv("""
            SELECT TOP 1 dk.MaDangKy, dk.TrangThaiDuyet, dk.TenDeTai, dk.TenGVHD, dk.MaDot, dk.TenDot,
                   dk.LanDangKy, dk.LyDoTuChoi, dk.NhanXetGVHD, dk.DuDieuKienBV, dk.NguonDeXuat, d.TrangThaiDot
            FROM vw_DangKyDeTai dk
            JOIN DOTDOAN d ON d.MaDot = dk.MaDot
            WHERE dk.MaSinhVien = @sv AND (@dot IS NULL OR dk.MaDot = @dot)
            ORDER BY CASE d.TrangThaiDot WHEN N'Đang mở' THEN 0 ELSE 1 END, dk.LanDangKy DESC
            """, P.Vc("@sv", maSv, 20), P.Vc("@dot", maDot, 20));
        return t.Rows.Count == 0 ? null : t;
    }

    public DataTable CongViecDot(string maDot) => Tv("""
        SELECT MaCongViec, TenCongViec, NgayBatDau, NgayKetThuc, HanNopBaoCao, MaDot
        FROM CONGVIEC WHERE MaDot = @dot ORDER BY NgayBatDau
        """, P.Vc("@dot", maDot, 20));

    public DataTable CongViecDangKy(string maDangKy) => Tv("""
        SELECT MaDangKy, MaCongViec, TenCongViec, NgayBatDau, NgayKetThuc, HanNopBaoCao,
               TrangThai, SoLanBaoCao, PhanTramMoiNhat, QuaHan
        FROM vw_CongViecDangKy WHERE MaDangKy = @ma ORDER BY HanNopBaoCao
        """, P.Vc("@ma", maDangKy, 20));

    public DataTable TienDo(string? maDot, string? maGv, string? maSv, bool chiChuaNhanXet) => Tv("""
        SELECT MaTienDo, MaDangKy, MaSinhVien, HoTenSV, MaDot, TenDeTai, MaGVHD, MaCongViec, TenCongViec,
               HanNopBaoCao, LanBaoCao, PhanTramTienDo, NoiDung, FileDinhKem, NgayNop, NopMuon,
               NhanXet, TrangThaiDuyetBC, NgayNhanXet, DaNhanXet
        FROM vw_TienDo
        WHERE (@dot IS NULL OR MaDot = @dot)
          AND (@gv IS NULL OR MaGVHD = @gv)
          AND (@sv IS NULL OR MaSinhVien = @sv)
          AND (@loc = 0 OR DaNhanXet = 0)
        ORDER BY NgayNop DESC
        """, P.Vc("@dot", maDot, 20), P.Vc("@gv", maGv, 20), P.Vc("@sv", maSv, 20), P.Bit("@loc", chiChuaNhanXet));

    public DataTable NopSanPham(string? maDot, string? maSv, string? maGv) => Tv("""
        SELECT MaNop, NgayNop, LoaiNop, DuongDanFile, TrangThaiNop, MaDangKy, MaSinhVien, HoTenSV,
               MaDot, TenDeTai, MaGVHD, HanNopSanPham
        FROM vw_NopSanPham
        WHERE (@dot IS NULL OR MaDot = @dot)
          AND (@sv IS NULL OR MaSinhVien = @sv)
          AND (@gv IS NULL OR MaGVHD = @gv)
        ORDER BY NgayNop DESC
        """, P.Vc("@dot", maDot, 20), P.Vc("@sv", maSv, 20), P.Vc("@gv", maGv, 20));

    public DataTable LichSinhVien(string maSv, string? maDot) => Tv("""
        SELECT MaBaoVe, TenHoiDong, NgayBaoVe, GioBatDau, PhongBaoVe, KetQua, TenDeTai, TenGVHD,
               MaDot, DaCongBo, DiemTrungBinh, SoPhieuCham
        FROM vw_LichBaoVe
        WHERE MaSinhVien = @sv AND (@dot IS NULL OR MaDot = @dot)
        ORDER BY NgayBaoVe DESC, GioBatDau
        """, P.Vc("@sv", maSv, 20), P.Vc("@dot", maDot, 20));

    public DataTable BuoiCham(string maGv, string? maDot) => Tv("""
        SELECT lb.MaBaoVe, lb.TenHoiDong, lb.NgayBaoVe, lb.GioBatDau, lb.PhongBaoVe, lb.HoTenSV, lb.TenDeTai,
               lb.TenGVHD, lb.MaDot, lb.DaCongBo, lb.KetQua, lb.DiemTrungBinh, tv.VaiTro,
               dg.DiemNoiDung, dg.DiemThuyetTrinh, dg.DiemPhanBien, dg.TongDiem, dg.NhanXet
        FROM vw_LichBaoVe lb
        JOIN THANHVIENHD tv ON tv.MaHoiDong = lb.MaHoiDong AND tv.MaGiangVien = @gv
        LEFT JOIN DANHGIA dg ON dg.MaBaoVe = lb.MaBaoVe AND dg.MaGiangVien = @gv
        WHERE (@dot IS NULL OR lb.MaDot = @dot)
        ORDER BY lb.NgayBaoVe, lb.GioBatDau
        """, P.Vc("@gv", maGv, 20), P.Vc("@dot", maDot, 20));

    public DataTable PhieuCham(string maBaoVe) => Tv("""
        SELECT TenGiangVien, VaiTro, DiemNoiDung, DiemThuyetTrinh, DiemPhanBien, TongDiem, NhanXet, NgayCham
        FROM vw_DanhGia WHERE MaBaoVe = @ma ORDER BY NgayCham
        """, P.Vc("@ma", maBaoVe, 20));

    public DataTable DangKyDuDieuKien(string? maDot) => Tv("""
        SELECT MaDangKy, HienThi, MaDot, TenDeTai, HoTenSV
        FROM vw_DangKyDuDieuKien
        WHERE (@dot IS NULL OR MaDot = @dot)
        ORDER BY HoTenSV
        """, P.Vc("@dot", maDot, 20));

    public DataTable ChoXacNhan(string maGv, string? maDot) => Tv("""
        SELECT dk.MaDangKy, dk.HoTenSV, dk.MaLop, dk.TenDeTai, dk.DuDieuKienBV, dk.NgayXacNhan,
               (SELECT COUNT(*) FROM NOPSANPHAM np
                WHERE np.MaDangKy = dk.MaDangKy AND np.TrangThaiNop <> N'Không hợp lệ') AS SanPhamHopLe
        FROM vw_DangKyDeTai dk
        WHERE dk.TrangThaiDuyet = N'Đã duyệt' AND dk.MaGVHD = @gv AND (@dot IS NULL OR dk.MaDot = @dot)
        ORDER BY dk.HoTenSV
        """, P.Vc("@gv", maGv, 20), P.Vc("@dot", maDot, 20));

    public DataTable HoiDong(string? maDot) => Tv("""
        SELECT h.MaHoiDong, h.TenHoiDong, h.DiaDiem, h.NgayBaoVe, h.MaDot, h.TenDot, h.SoThanhVien, h.SoBuoiBaoVe, d.DaCongBo
        FROM vw_HoiDong h
        JOIN DOTDOAN d ON d.MaDot = h.MaDot
        WHERE (@dot IS NULL OR h.MaDot = @dot)
        ORDER BY h.NgayBaoVe DESC
        """, P.Vc("@dot", maDot, 20));

    public DataTable ThanhVien(string maHoiDong) => Tv("""
        SELECT MaHoiDong, MaGiangVien, HoTen, HocVi, VaiTro
        FROM vw_ThanhVienHoiDong WHERE MaHoiDong = @ma
        ORDER BY CASE VaiTro WHEN N'Chủ tịch' THEN 1 WHEN N'Thư ký' THEN 2 WHEN N'Phản biện' THEN 3 ELSE 4 END, HoTen
        """, P.Vc("@ma", maHoiDong, 20));

    public DataTable LichHoiDong(string maHoiDong) => Tv("""
        SELECT MaBaoVe, MaDangKy, GioBatDau, PhongBaoVe, HoTenSV, TenDeTai, TenGVHD, KetQua, SoPhieuCham, DiemTrungBinh, DaCongBo
        FROM vw_LichBaoVe WHERE MaHoiDong = @ma ORDER BY GioBatDau
        """, P.Vc("@ma", maHoiDong, 20));

    public DataTable ThongBaoCuaToi() => Tv("""
        SELECT MaThongBao, TieuDe, NoiDung, LoaiThongBao, NgayGui, TenNguoiGui, DaDoc, NgayDoc
        FROM vw_ThongBaoNguoiNhan WHERE MaNguoiNhan = @u ORDER BY NgayGui DESC
        """, P.Vc("@u", Toi, 50));

    public DataTable ThongBaoDaGui() => Tv("""
        SELECT MaThongBao, TieuDe, LoaiThongBao, NgayGui, NguoiGui, SoNguoiNhan, SoDaDoc
        FROM vw_ThongBaoDaGui ORDER BY NgayGui DESC
        """);

    public DataTable ThongKe(string? maDot) => Tv("""
        SELECT t.MaDot, t.TenDot, t.TrangThaiDot, t.DaCongBo, t.SoSinhVienHieuLuc, t.SoDangKyCho, t.SoDangKyDaDuyet,
               t.SoDangKyTuChoi, t.SoDangKyDong, t.SoCongViecQuaHan, t.PhanTramHoanThanh, t.SoBaoCaoChoNhanXet,
               t.SoBuoiBaoVe, t.SoDat, t.SoKhongDat, t.SoDaCham, t.SoDatTamTinh, t.DiemTrungBinh
        FROM vw_ThongKeDot t JOIN DOTDOAN d ON d.MaDot = t.MaDot
        WHERE (@dot IS NULL OR t.MaDot = @dot)
        ORDER BY CASE t.TrangThaiDot WHEN N'Đang mở' THEN 0 WHEN N'Chuẩn bị' THEN 1 ELSE 2 END,
                 d.NamHoc DESC, d.HocKi DESC, t.TenDot
        """, P.Vc("@dot", maDot, 20));

    /// <summary>Công việc quá hạn của các đăng ký còn hiệu lực (Đã duyệt) trong một đợt.</summary>
    public DataTable ViecQuaHan(string maDot) => Tv("""
        SELECT c.MaSinhVien, c.HoTenSV, c.TenCongViec, c.HanNopBaoCao,
               DATEDIFF(DAY, c.HanNopBaoCao, CAST(GETDATE() AS DATE)) AS SoNgayTre,
               gv.HoTen AS TenGVHD, CAST(ISNULL(c.PhanTramMoiNhat, 0) AS INT) AS PhanTram
        FROM vw_CongViecDangKy c
        JOIN DANGKYDETAI x ON x.MaDangKy = c.MaDangKy
        JOIN GIANGVIEN gv  ON gv.MaGiangVien = c.MaGVHD
        WHERE c.MaDot = @dot AND c.QuaHan = 1 AND x.TrangThaiDuyet = N'Đã duyệt'
        ORDER BY SoNgayTre DESC, c.HoTenSV
        """, P.Vc("@dot", maDot, 20));

    public DataTable TaiHuongDan(string? maDot, string? maGv) => Tv("""
        SELECT MaGiangVien, HoTen, HanMucHuongDan, MaDot, TenDot, SoSinhVienHuongDan, SoDeTai
        FROM vw_TaiHuongDan
        WHERE (@dot IS NULL OR MaDot = @dot) AND (@gv IS NULL OR MaGiangVien = @gv)
        ORDER BY TenDot, HoTen
        """, P.Vc("@dot", maDot, 20), P.Vc("@gv", maGv, 20));

    public DataTable Lop() => Tv("SELECT MaLop, TenLop, HeDaoTao FROM LOP ORDER BY MaLop");
    public DataTable BoMon() => Tv("SELECT MaBoMon, TenBoMon, VanPhong FROM BOMON ORDER BY MaBoMon");
    public DataTable HocPhan() => Tv("SELECT MaHocPhan, TenHocPhan, SoTinChi FROM HOCPHAN ORDER BY MaHocPhan");

    public DataTable SinhVien() => Tv("""
        SELECT MaSinhVien, HoTen, GioiTinh, NgaySinh, Email, SoDienThoai, DiaChi, MaLop, TenLop, CoTaiKhoan
        FROM vw_SinhVien ORDER BY MaSinhVien
        """);

    public DataTable GiangVien() => Tv("""
        SELECT MaGiangVien, HoTen, GioiTinh, Email, SoDienThoai, HocHam, HocVi, ChuyenMon, HanMucHuongDan, MaBoMon, TenBoMon, CoTaiKhoan
        FROM vw_GiangVien ORDER BY MaGiangVien
        """);

    public DataTable TaiKhoan(string? nhom = null) => nhom switch
    {
        "sv" => Tv("""
            SELECT tk.TenDangNhap, tk.VaiTro, tk.TrangThai, tk.MaSinhVien, tk.MaGiangVien, tk.HoTen, tk.Email,
                   tk.NgayTao, tk.LanDangNhapCuoi, sv.MaLop,
                   CASE WHEN sv.MaLop LIKE N'%.%.%' THEN N'K' + PARSENAME(sv.MaLop, 2) END AS Khoa
            FROM vw_TaiKhoan tk
            LEFT JOIN SINHVIEN sv ON sv.MaSinhVien = tk.MaSinhVien
            WHERE tk.VaiTro = N'Sinh viên'
            ORDER BY tk.TenDangNhap
            """),
        "gv" => Tv("""
            SELECT TenDangNhap, VaiTro, TrangThai, MaSinhVien, MaGiangVien, HoTen, Email, NgayTao, LanDangNhapCuoi
            FROM vw_TaiKhoan WHERE VaiTro IN (N'Giảng viên', N'Trưởng bộ môn')
            ORDER BY VaiTro, TenDangNhap
            """),
        _ => Tv("""
            SELECT TenDangNhap, VaiTro, TrangThai, MaSinhVien, MaGiangVien, HoTen, Email, NgayTao, LanDangNhapCuoi
            FROM vw_TaiKhoan ORDER BY VaiTro, TenDangNhap
            """)
    };

    public DataTable CacKhoa() => Tv("""
        SELECT DISTINCT N'K' + PARSENAME(MaLop, 2) AS Khoa
        FROM LOP
        WHERE MaLop LIKE N'%.%.%' AND PARSENAME(MaLop, 2) IS NOT NULL
        ORDER BY Khoa
        """);

    public DataTable NhatKy(string? nhom = null) => nhom switch
    {
        "sv" => Tv("""
            SELECT TOP 400 nk.ThoiGian, nk.TenDangNhap, nk.HanhDong, nk.DoiTuong, nk.ChiTiet
            FROM NHATKY nk
            WHERE EXISTS (
                SELECT 1 FROM TAIKHOAN tk
                WHERE tk.TenDangNhap = nk.TenDangNhap AND tk.VaiTro = N'Sinh viên')
            ORDER BY nk.ThoiGian DESC
            """),
        "gv" => Tv("""
            SELECT TOP 400 nk.ThoiGian, nk.TenDangNhap, nk.HanhDong, nk.DoiTuong, nk.ChiTiet
            FROM NHATKY nk
            WHERE EXISTS (
                SELECT 1 FROM TAIKHOAN tk
                WHERE tk.TenDangNhap = nk.TenDangNhap AND tk.VaiTro IN (N'Giảng viên', N'Trưởng bộ môn'))
               OR nk.TenDangNhap IS NULL
            ORDER BY nk.ThoiGian DESC
            """),
        _ => Tv("""
            SELECT TOP 400 ThoiGian, TenDangNhap, HanhDong, DoiTuong, ChiTiet
            FROM NHATKY ORDER BY ThoiGian DESC
            """)
    };

    public void LopLuu(string ma, string ten, string he) =>
        Sp("sp_Lop_Luu", P.Vc("@MaLop", ma, 20), P.Nv("@TenLop", ten), P.Nv("@HeDaoTao", he));

    public void BoMonLuu(string ma, string ten, string? vanPhong) =>
        Sp("sp_BoMon_Luu", P.Vc("@MaBoMon", ma, 20), P.Nv("@TenBoMon", ten), P.Nv("@VanPhong", vanPhong));

    public void HocPhanLuu(string ma, string ten, int tinChi) =>
        Sp("sp_HocPhan_Luu", P.Vc("@MaHocPhan", ma, 20), P.Nv("@TenHocPhan", ten), P.So("@SoTinChi", tinChi));

    public void SinhVienLuu(string ma, string hoTen, string gioiTinh, DateTime ngaySinh, string email,
        string? sdt, string? diaChi, string maLop, bool taoTaiKhoan) =>
        Sp("sp_SinhVien_Luu",
            P.Vc("@MaSinhVien", ma, 20), P.Nv("@HoTen", hoTen), P.Nv("@GioiTinh", gioiTinh), P.Ngay("@NgaySinh", ngaySinh),
            P.Vc("@Email", email, 120), P.Vc("@SoDienThoai", sdt, 20), P.Nv("@DiaChi", diaChi),
            P.Vc("@MaLop", maLop, 20), P.Bit("@TaoTaiKhoan", taoTaiKhoan));

    public void GiangVienLuu(string ma, string hoTen, string? gioiTinh, string email, string? sdt,
        string? hocHam, string? hocVi, string? chuyenMon, int hanMuc, string maBoMon, bool taoTaiKhoan) =>
        Sp("sp_GiangVien_Luu",
            P.Vc("@MaGiangVien", ma, 20), P.Nv("@HoTen", hoTen), P.Nv("@GioiTinh", gioiTinh), P.Vc("@Email", email, 120),
            P.Vc("@SoDienThoai", sdt, 20), P.Nv("@HocHam", hocHam), P.Nv("@HocVi", hocVi), P.Nv("@ChuyenMon", chuyenMon),
            P.Nho("@HanMucHuongDan", hanMuc), P.Vc("@MaBoMon", maBoMon, 20), P.Bit("@TaoTaiKhoan", taoTaiKhoan));

    public void DanhMucXoa(string bang, string ma) =>
        Sp("sp_DanhMuc_Xoa", P.Vc("@Bang", bang, 30), P.Vc("@Ma", ma, 20), P.Vc("@NguoiThucHien", Toi, 50));

    public void DotLuu(string ma, string maHocPhan, int hocKi, string namHoc, DateTime mo, DateTime dong,
        DateTime? hanNop, DateTime? ngayBaoVe, string trangThai) =>
        Sp("sp_DotDoAn_Luu",
            P.Vc("@MaDot", ma, 20), P.Vc("@MaHocPhan", maHocPhan, 20), P.Nho("@HocKi", hocKi), P.Vc("@NamHoc", namHoc, 20),
            P.Ngay("@NgayMoDK", mo), P.Ngay("@NgayDongDK", dong), P.Ngay("@HanNopSanPham", hanNop),
            P.Ngay("@NgayBatDauBaoVe", ngayBaoVe), P.Nv("@TrangThaiDot", trangThai), P.Vc("@NguoiThucHien", Toi, 50));

    public void CongViecLuu(string? ma, string maDot, string ten, DateTime batDau, DateTime ketThuc, DateTime han) =>
        Sp("sp_CongViec_Luu", P.Vc("@MaCongViec", ma, 20), P.Vc("@MaDot", maDot, 20), P.Nv("@TenCongViec", ten),
            P.Ngay("@NgayBatDau", batDau), P.Ngay("@NgayKetThuc", ketThuc), P.Ngay("@HanNopBaoCao", han));

    public void DeTaiLuu(string? ma, string ten, string? moTa, string loai, string maDot, string maGv, string trangThai) =>
        Sp("sp_DeTai_Luu", P.Vc("@MaDeTai", ma, 20), P.Nv("@TenDeTai", ten), P.Nv("@MoTa", moTa), P.Nv("@LoaiDeTai", loai),
            P.Vc("@MaDot", maDot, 20), P.Vc("@MaGiangVien", maGv, 20), P.Nv("@TrangThai", trangThai), P.Vc("@TenDangNhap", Toi, 50));

    public void DangKyTao(string maDeTai) =>
        Sp("sp_DangKy_Tao", P.Vc("@MaDeTai", maDeTai, 20), P.Vc("@TenDangNhap", Toi, 50), P.Vc("@MaDot", null, 20));

    public void DeTaiDeXuat(string maDot, string ten, string moTa, string loai, string maGv) =>
        Sp("sp_DeTai_DeXuat", P.Vc("@MaDeTai", null, 20), P.Vc("@MaDot", maDot, 20), P.Nv("@TenDeTai", ten),
            P.Nv("@MoTa", moTa), P.Nv("@LoaiDeTai", loai), P.Vc("@MaGiangVien", maGv, 20), P.Vc("@TenDangNhap", Toi, 50));

    public void DangKyDong(string ma, string lyDo) =>
        Sp("sp_DangKy_Dong", P.Vc("@MaDangKy", ma, 20), P.Nv("@LyDo", lyDo), P.Vc("@TenDangNhap", Toi, 50));

    public void DangKyNhanXet(string ma, string nhanXet) =>
        Sp("sp_DangKy_NhanXet", P.Vc("@MaDangKy", ma, 20), P.Nv("@NhanXet", nhanXet), P.Vc("@TenDangNhap", Toi, 50));

    public void DangKyDuyet(string ma, string ketQua, string? nhanXet) =>
        Sp("sp_DangKy_Duyet", P.Vc("@MaDangKy", ma, 20), P.Nv("@KetQua", ketQua), P.Nv("@NhanXet", nhanXet), P.Vc("@TenDangNhap", Toi, 50));

    public void XacNhanDuDieuKien(string ma) =>
        Sp("sp_DangKy_XacNhanDuDieuKien", P.Vc("@MaDangKy", ma, 20), P.Vc("@TenDangNhap", Toi, 50));

    public void TienDoNop(string maDangKy, string maCongViec, int phanTram, string noiDung, string? file) =>
        Sp("sp_TienDo_Nop", P.Vc("@MaDangKy", maDangKy, 20), P.Vc("@MaCongViec", maCongViec, 20),
            P.Nho("@PhanTramTienDo", phanTram), P.Nv("@NoiDung", noiDung), P.Nv("@FileDinhKem", file), P.Vc("@TenDangNhap", Toi, 50));

    public void TienDoNhanXet(string maTienDo, string nhanXet, string trangThai) =>
        Sp("sp_TienDo_NhanXet", P.Vc("@MaTienDo", maTienDo, 20), P.Nv("@NhanXet", nhanXet),
            P.Nv("@TrangThaiDuyetBC", trangThai), P.Vc("@TenDangNhap", Toi, 50));

    public void GhiNopSanPham(string maDangKy, string loai, string duongDan) =>
        Sp("sp_NopSanPham_Nop", P.Vc("@MaDangKy", maDangKy, 20), P.Nv("@LoaiNop", loai),
            P.Nv("@DuongDanFile", duongDan), P.Vc("@TenDangNhap", Toi, 50));

    public void KiemTraSanPham(string maNop, bool hopLe) =>
        Sp("sp_NopSanPham_KiemTra", P.Vc("@MaNop", maNop, 20), P.Bit("@HopLe", hopLe), P.Vc("@TenDangNhap", Toi, 50));

    public void HoiDongLuu(string? ma, string ten, string? diaDiem, DateTime ngay, string maDot) =>
        Sp("sp_HoiDong_Luu", P.Vc("@MaHoiDong", ma, 20), P.Nv("@TenHoiDong", ten), P.Nv("@DiaDiem", diaDiem),
            P.Ngay("@NgayBaoVe", ngay), P.Vc("@MaDot", maDot, 20), P.Vc("@TenDangNhap", Toi, 50));

    public void ThemThanhVien(string maHoiDong, string maGv, string vaiTro) =>
        Sp("sp_HoiDong_ThemThanhVien", P.Vc("@MaHoiDong", maHoiDong, 20), P.Vc("@MaGiangVien", maGv, 20),
            P.Nv("@VaiTro", vaiTro), P.Vc("@TenDangNhap", Toi, 50));

    public void XoaThanhVien(string maHoiDong, string maGv) =>
        Sp("sp_HoiDong_XoaThanhVien", P.Vc("@MaHoiDong", maHoiDong, 20), P.Vc("@MaGiangVien", maGv, 20), P.Vc("@TenDangNhap", Toi, 50));

    public void XepLich(string maDangKy, string maHoiDong, TimeSpan gio, string phong) =>
        Sp("sp_BaoVe_XepLich", P.Vc("@MaDangKy", maDangKy, 20), P.Vc("@MaHoiDong", maHoiDong, 20),
            P.Gio("@GioBatDau", gio), P.Nv("@PhongBaoVe", phong), P.Vc("@TenDangNhap", Toi, 50));

    public void HuyLich(string maBaoVe) =>
        Sp("sp_BaoVe_HuyLich", P.Vc("@MaBaoVe", maBaoVe, 20), P.Vc("@TenDangNhap", Toi, 50));

    public void ChamDiem(string maBaoVe, decimal noiDung, decimal thuyetTrinh, decimal phanBien, string? nhanXet) =>
        Sp("sp_DanhGia_Luu", P.Vc("@MaBaoVe", maBaoVe, 20), P.Tien("@DiemNoiDung", noiDung),
            P.Tien("@DiemThuyetTrinh", thuyetTrinh), P.Tien("@DiemPhanBien", phanBien),
            P.Nv("@NhanXet", nhanXet), P.Vc("@TenDangNhap", Toi, 50));

    public void CongBo(string maDot) =>
        Sp("sp_CongBoKetQua", P.Vc("@MaDot", maDot, 20), P.Vc("@TenDangNhap", Toi, 50));

    public void GuiThongBao(string tieuDe, string noiDung, string loai, string doiTuong, string? maDot) =>
        Sp("sp_ThongBao_Gui", P.Nv("@TieuDe", tieuDe), P.Nv("@NoiDung", noiDung), P.Nv("@LoaiThongBao", loai),
            P.Nv("@DoiTuong", doiTuong), P.Vc("@MaDot", maDot, 20), P.Vc("@TenDangNhap", Toi, 50));

    public void DaDoc(string? maThongBao) =>
        Sp("sp_ThongBao_DaDoc", P.Vc("@MaThongBao", maThongBao, 20), P.Vc("@TenDangNhap", Toi, 50));

    public void TaiKhoanLuu(string ten, string? matKhau, string vaiTro, string trangThai,
        string? maSv, string? maGv, string? hoTen) =>
        Sp("sp_TaiKhoan_Luu", P.Vc("@TenDangNhap", ten, 50), P.Nv("@MatKhau", matKhau), P.Nv("@VaiTro", vaiTro),
            P.Nv("@TrangThai", trangThai), P.Vc("@MaSinhVien", maSv, 20), P.Vc("@MaGiangVien", maGv, 20),
            P.Nv("@HoTen", hoTen), P.Vc("@NguoiThucHien", Toi, 50));

    public void DatLaiMatKhau(string ten, string matKhauMoi) =>
        Sp("sp_TaiKhoan_DatLaiMatKhau", P.Vc("@TenDangNhap", ten, 50), P.Nv("@MatKhauMoi", matKhauMoi), P.Vc("@NguoiThucHien", Toi, 50));

    public void SaoLuu(string duongDan)
    {
        var csb = new Microsoft.Data.SqlClient.SqlConnectionStringBuilder(_db.ConnectionString);
        var db = string.IsNullOrWhiteSpace(csb.InitialCatalog) ? "QLDoAn" : csb.InitialCatalog;
        var ten = "[" + db.Replace("]", "]]") + "]";
        _db.ThucThi(
            $"BACKUP DATABASE {ten} TO DISK = @p WITH FORMAT, INIT, NAME = N'QLDoAn'",
            CommandType.Text, 0, P.Nv("@p", duongDan));
    }
}
