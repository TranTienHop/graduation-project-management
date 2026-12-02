namespace QLDA.WinForms.Ui;

class Trang : UserControl
{
    readonly TableLayoutPanel _khung;
    readonly Label _tieuDe;
    readonly Label _phu;
    readonly FlowLayoutPanel _hanhDong;
    readonly Panel _banner;
    readonly Label _bannerChu;
    public Panel Than { get; }

    public Trang()
    {
        BackColor = Mau.Nen;
        Padding = new Padding(24, 16, 24, 16);
        Font = Mau.ChuThuong;

        Than = new Panel { Dock = DockStyle.Fill, BackColor = Mau.Nen, Margin = new Padding(0, 8, 0, 0) };
        _bannerChu = new Label { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Font = Mau.ChuNho };
        _banner = new Panel { Dock = DockStyle.Fill, Visible = false, Margin = new Padding(0, 4, 0, 4), Padding = new Padding(12, 4, 12, 4) };
        _banner.Controls.Add(_bannerChu);
        _hanhDong = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            WrapContents = true,
            FlowDirection = FlowDirection.LeftToRight,
            BackColor = Mau.Nen,
            Margin = new Padding(0),
            Padding = new Padding(0, 8, 0, 0)
        };
        _phu = new Label
        {
            Dock = DockStyle.Fill,
            ForeColor = Mau.Phu,
            Font = Mau.ChuThuong,
            TextAlign = ContentAlignment.MiddleLeft,
            Margin = new Padding(0)
        };
        _tieuDe = new Label
        {
            Dock = DockStyle.Fill,
            Font = Mau.ChuTieuDe,
            ForeColor = Mau.Chu,
            TextAlign = ContentAlignment.MiddleLeft,
            Margin = new Padding(0)
        };

        _khung = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 5,
            BackColor = Mau.Nen,
            Margin = new Padding(0)
        };
        _khung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        _khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
        _khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
        _khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 0));
        _khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 0));
        _khung.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        _khung.Controls.Add(_tieuDe, 0, 0);
        _khung.Controls.Add(_phu, 0, 1);
        _khung.Controls.Add(_hanhDong, 0, 2);
        _khung.Controls.Add(_banner, 0, 3);
        _khung.Controls.Add(Than, 0, 4);
        Controls.Add(_khung);
    }

    void CaoHang(int hang, int cao) => _khung.RowStyles[hang].Height = cao;

    public void DatTieuDe(string tieuDe, string phu = "")
    {
        _tieuDe.Text = tieuDe;
        _phu.Text = phu;
        var coPhu = !string.IsNullOrWhiteSpace(phu);
        _phu.Visible = coPhu;
        CaoHang(1, coPhu ? 26 : 0);
    }

    public NutBam ThemNut(string text, Action click, KieuNut kieu = KieuNut.Phu)
    {
        var n = new NutBam(text, kieu);
        n.Nut.Click += (_, _) => click();
        _hanhDong.Controls.Add(n);
        CaoHang(2, 52);
        return n;
    }

    public void Bao(string noiDung, bool thanhCong)
    {
        _banner.Visible = true;
        _banner.BackColor = thanhCong ? Mau.OnNen : Mau.LoiNen;
        _bannerChu.ForeColor = thanhCong ? Mau.OnChu : Mau.LoiChu;
        _bannerChu.Text = noiDung;
        CaoHang(3, 44);
    }

    public void BaoTin(string noiDung)
    {
        _banner.Visible = true;
        _banner.BackColor = Mau.TinNen;
        _bannerChu.ForeColor = Mau.TinChu;
        _bannerChu.Text = noiDung;
        CaoHang(3, 44);
    }

    public void AnBao()
    {
        _banner.Visible = false;
        _bannerChu.Text = "";
        CaoHang(3, 0);
    }

    public virtual void Tai() { }

    public bool Chay(Action viec, string? thanhCong = null)
    {
        try
        {
            viec();
            if (thanhCong is null) AnBao();
            else Bao(thanhCong, true);
            return true;
        }
        catch (Exception ex)
        {
            Bao(ex.Message, false);
            return false;
        }
    }
}

sealed class MucDot
{
    public string? Ma { get; init; }
    public string Ten { get; init; } = "Tất cả đợt";
    public string TrangThai { get; init; } = "";
    public bool DaCongBo { get; init; }
    public DateTime? Mo { get; init; }
    public DateTime? Dong { get; init; }
    public bool DangMo => TrangThai == "Đang mở";
    public bool TrongCuaSo =>
        DangMo && Mo is not null && Dong is not null &&
        DateTime.Today >= Mo.Value.Date && DateTime.Today <= Dong.Value.Date;
    public override string ToString() => Ten;
}

static class BoLoc
{
    public static MucDot HienTai { get; private set; } = new();
    public static void Chon(MucDot muc) => HienTai = muc;
}

static class CuaSo
{
    public static Action<string?>? NapLaiDot;
    public static Action? MoThongBao;
    /// <summary>Mở một trang theo khóa menu (bỏ qua nếu vai trò hiện tại không có trang đó).</summary>
    public static Action<string>? MoTrang;
    public static Action? NapChuong;
}

static class Phien
{
    public static CauHinh CauHinh { get; private set; } = CauHinh.Tai();
    public static CoSoDuLieu? Db { get; private set; }
    public static DichVu? Dv { get; private set; }
    public static NguoiDung? Nguoi { get; private set; }

    public static DichVu Goi => Dv ?? throw new LoiUngDung("Chưa kết nối cơ sở dữ liệu.");
    public static NguoiDung Toi => Nguoi ?? throw new LoiUngDung("Chưa đăng nhập.");

    public static void Nap(CauHinh c)
    {
        CauHinh = c;
        Db = new CoSoDuLieu(c.ConnectionString);
        Dv = new DichVu(Db);
    }

    public static void Gan(NguoiDung n)
    {
        Nguoi = n;
        if (Db is not null) Db.TenDangNhap = n.TenDangNhap;
    }

    public static void DangXuat()
    {
        Nguoi = null;
        if (Db is not null) Db.TenDangNhap = null;
    }
}
