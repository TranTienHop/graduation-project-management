using System.Reflection;

namespace QLDA.WinForms.Ui;

static class Mau
{
    public static readonly Color Navy = Color.FromArgb(27, 47, 110);
    public static readonly Color NavyNhat = Color.FromArgb(36, 62, 140);
    public static readonly Color Vang = Color.FromArgb(224, 180, 58);
    public static readonly Color Nen = Color.FromArgb(244, 246, 251);
    public static readonly Color Chu = Color.FromArgb(28, 35, 51);
    public static readonly Color Phu = Color.FromArgb(71, 85, 105);
    public static readonly Color Vien = Color.FromArgb(226, 230, 240);
    public static readonly Color Trang = Color.White;
    public static readonly Color Chon = Color.FromArgb(232, 238, 252);
    public static readonly Color LoiNen = Color.FromArgb(253, 236, 234);
    public static readonly Color LoiChu = Color.FromArgb(159, 29, 29);
    public static readonly Color OnNen = Color.FromArgb(231, 246, 238);
    public static readonly Color OnChu = Color.FromArgb(20, 108, 67);
    public static readonly Color TinNen = Color.FromArgb(232, 241, 251);
    public static readonly Color TinChu = Color.FromArgb(27, 79, 138);

    public static readonly Font ChuThuong = new("Segoe UI", 10.5f);
    public static readonly Font ChuNho = new("Segoe UI", 9f);
    public static readonly Font ChuDam = new("Segoe UI", 10.5f, FontStyle.Bold);
    public static readonly Font ChuTieuDe = new("Segoe UI", 18f, FontStyle.Bold);
    public static readonly Font ChuMuc = new("Segoe UI", 12f, FontStyle.Bold);
    public static readonly Font ChuSo = new("Segoe UI", 15f, FontStyle.Bold);
}

static class Anh
{
    public static readonly Image Truong = Tai("logo_truong.png");
    public static readonly Image BoMon = Tai("logo_bomon.png");

    public static Bitmap BanSao(Image goc) => new(goc);

    static Bitmap Tai(string ten)
    {
        var asm = typeof(Anh).Assembly;
        var full = asm.GetManifestResourceNames().FirstOrDefault(n => n.EndsWith(ten, StringComparison.OrdinalIgnoreCase))
            ?? throw new InvalidOperationException("Không thấy tài nguyên " + ten);
        using var s = asm.GetManifestResourceStream(full)!;
        using var goc = Image.FromStream(s);
        return new Bitmap(goc);
    }
}
