namespace QLDA.Data;

public sealed class NguoiDung
{
    public required string TenDangNhap { get; init; }
    public required string VaiTro { get; init; }
    public string? MaSinhVien { get; init; }
    public string? MaGiangVien { get; init; }
    public required string HoTen { get; init; }
    public string? Email { get; init; }

    public bool LaSinhVien => VaiTro == "Sinh viên";
    public bool LaGiangVien => VaiTro == "Giảng viên";
    public bool LaTruongBoMon => VaiTro == "Trưởng bộ môn";
}
