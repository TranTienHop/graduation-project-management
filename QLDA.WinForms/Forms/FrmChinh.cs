namespace QLDA.WinForms;

sealed class FrmChinh : Form
{
    public bool DangXuat { get; private set; }

    readonly Panel _host = new() { Dock = DockStyle.Fill, BackColor = Mau.Nen };
    readonly ComboBox _dot = new() { DropDownStyle = ComboBoxStyle.DropDownList, Font = Mau.ChuThuong, Width = 340 };
    readonly Button _chuong;
    readonly Button _doiMk;
    readonly Button _thoat;
    readonly Label _tenNguoi;
    readonly Label _lbDot = new() { Text = "Đợt", AutoSize = true, ForeColor = Mau.Phu, Font = Mau.ChuNho };
    readonly Panel _top = new() { Dock = DockStyle.Top, Height = 72, BackColor = Mau.Trang };
    readonly Dictionary<string, Trang> _mo = new();
    readonly Dictionary<string, Func<Trang>> _tao = new();
    readonly List<Button> _nav = [];
    bool _dangNap;

    public FrmChinh()
    {
        var nguoi = Phien.Toi;
        Text = "Quản lý đồ án — " + nguoi.HoTen;
        StartPosition = FormStartPosition.CenterScreen;
        WindowState = FormWindowState.Maximized;
        MinimumSize = new Size(1180, 720);
        Size = new Size(1360, 840);
        BackColor = Mau.Nen;
        Font = Mau.ChuThuong;

        var nav = new Panel { Dock = DockStyle.Left, Width = 248, BackColor = Mau.Navy };
        var dau = new Panel { Dock = DockStyle.Top, Height = 88, BackColor = Mau.Navy };
        dau.Controls.Add(new PictureBox { Image = Anh.BanSao(Anh.BoMon), SizeMode = PictureBoxSizeMode.Zoom, Size = new Size(40, 40), Location = new Point(16, 24), BackColor = Mau.Navy });
        dau.Controls.Add(new Label
        {
            Text = "QL Đồ án",
            ForeColor = Color.White,
            Font = Mau.ChuMuc,
            AutoSize = true,
            Location = new Point(64, 22)
        });
        dau.Controls.Add(new Label
        {
            Text = "Bộ môn CNTT",
            ForeColor = Mau.Vang,
            Font = Mau.ChuNho,
            AutoSize = true,
            Location = new Point(64, 48)
        });
        var danh = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            BackColor = Mau.Navy,
            Padding = new Padding(12, 8, 12, 12)
        };
        nav.Controls.Add(danh);
        nav.Controls.Add(dau);

        List<Control>? conNhom = null;
        foreach (var muc in MucDieuHuong(nguoi.VaiTro))
        {
            if (muc.LaNhom)
            {
                conNhom = [];
                var mo = true;
                var tenNhom = muc.Nhan.ToUpperInvariant();
                var hang = new Panel
                {
                    Width = 224,
                    Height = 32,
                    Margin = new Padding(0, 10, 0, 2),
                    BackColor = Mau.Navy,
                    Cursor = Cursors.Hand
                };
                var lbTen = new Label
                {
                    Text = tenNhom,
                    Dock = DockStyle.Fill,
                    ForeColor = Mau.Vang,
                    Font = Mau.ChuNho,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Padding = new Padding(8, 0, 0, 0),
                    Cursor = Cursors.Hand
                };
                var lbMui = new Label
                {
                    Text = "▼",
                    Dock = DockStyle.Right,
                    Width = 28,
                    ForeColor = Mau.Vang,
                    Font = Mau.ChuNho,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Cursor = Cursors.Hand
                };
                var danhCon = conNhom;
                void DoiTrangThai()
                {
                    mo = !mo;
                    lbMui.Text = mo ? "▼" : "▶";
                    foreach (var c in danhCon)
                        c.Visible = mo;
                }
                hang.Click += (_, _) => DoiTrangThai();
                lbTen.Click += (_, _) => DoiTrangThai();
                lbMui.Click += (_, _) => DoiTrangThai();
                hang.Controls.Add(lbTen);
                hang.Controls.Add(lbMui);
                danh.Controls.Add(hang);
                continue;
            }

            _tao[muc.Khoa] = muc.Tao!;
            var nut = new Button
            {
                Text = muc.Nhan,
                Tag = muc.Khoa,
                Width = muc.Con ? 210 : 224,
                Height = 40,
                Margin = new Padding(muc.Con ? 14 : 0, 2, 0, 2),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.FromArgb(214, 222, 240),
                BackColor = Mau.Navy,
                Font = Mau.ChuThuong,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(muc.Con ? 18 : 12, 0, 0, 0),
                Cursor = Cursors.Hand
            };
            nut.FlatAppearance.BorderSize = 0;
            nut.FlatAppearance.MouseOverBackColor = Mau.NavyNhat;
            var khoa = muc.Khoa;
            nut.Click += (_, _) => Hien(khoa);
            _nav.Add(nut);
            danh.Controls.Add(nut);
            if (muc.Con && conNhom is not null)
                conNhom.Add(nut);
            else
                conNhom = null;
        }

        _top.Paint += (_, e) =>
        {
            using var pen = new Pen(Mau.Vien);
            e.Graphics.DrawLine(pen, 0, _top.Height - 1, _top.Width, _top.Height - 1);
        };
        _top.Controls.Add(new PictureBox { Image = Anh.BanSao(Anh.Truong), SizeMode = PictureBoxSizeMode.Zoom, Size = new Size(36, 36), Location = new Point(16, 18), BackColor = Mau.Trang });
        _top.Controls.Add(new PictureBox { Image = Anh.BanSao(Anh.BoMon), SizeMode = PictureBoxSizeMode.Zoom, Size = new Size(36, 36), Location = new Point(58, 18), BackColor = Mau.Trang });
        _top.Controls.Add(new Label
        {
            Text = "Quản lý đồ án",
            Font = Mau.ChuDam,
            ForeColor = Mau.Chu,
            AutoSize = true,
            Location = new Point(106, 14)
        });
        _tenNguoi = new Label
        {
            Text = nguoi.HoTen + "  ·  " + nguoi.VaiTro,
            Font = Mau.ChuNho,
            ForeColor = Mau.Phu,
            AutoEllipsis = true,
            AutoSize = false,
            Location = new Point(106, 38),
            Height = 22
        };
        _chuong = Kit.Nut("Thông báo", KieuNut.Phu);
        _doiMk = Kit.Nut("Đổi mật khẩu", KieuNut.Phu);
        _thoat = Kit.Nut("Đăng xuất", KieuNut.Phu);
        _chuong.Click += (_, _) => Hien("tb");
        _doiMk.Click += (_, _) => DoiMatKhau();
        _thoat.Click += (_, _) => { DangXuat = true; Close(); };
        _top.Controls.AddRange([_lbDot, _dot, _chuong, _doiMk, _thoat, _tenNguoi]);
        _top.Resize += (_, _) => XepTren();

        var khung = new Panel { Dock = DockStyle.Fill, BackColor = Mau.Nen };
        khung.Controls.Add(_host);
        khung.Controls.Add(_top);

        Controls.Add(khung);
        Controls.Add(nav);

        _dot.SelectedIndexChanged += (_, _) =>
        {
            if (_dangNap || _dot.SelectedItem is not MucDot m) return;
            BoLoc.Chon(m);
            if (_host.Controls.Count == 1 && _host.Controls[0] is Trang trang)
            {
                try { trang.Tai(); }
                catch (Exception ex) { trang.Bao(ex.Message, false); }
            }
        };

        CuaSo.NapLaiDot = NapDot;
        CuaSo.MoThongBao = () => Hien("tb");
        CuaSo.MoTrang = k => { if (_tao.ContainsKey(k)) Hien(k); };
        CuaSo.NapChuong = CapNhatChuong;
        Load += (_, _) =>
        {
            NapDot(null);
            if (_nav.Count > 0) Hien((string)_nav[0].Tag!);
            XepTren();
        };
    }

    void XepTren()
    {
        var x = _top.ClientSize.Width - 16;
        DatPhai(_thoat, ref x);
        DatPhai(_doiMk, ref x);
        DatPhai(_chuong, ref x);
        x -= 8;
        _dot.Left = x - _dot.Width;
        _dot.Top = 20;
        _lbDot.Left = _dot.Left - _lbDot.PreferredWidth - 8;
        _lbDot.Top = 26;
        _tenNguoi.Width = Math.Max(40, _lbDot.Left - _tenNguoi.Left - 16);
    }

    static void DatPhai(Button nut, ref int x)
    {
        nut.Top = 18;
        nut.Left = x - nut.Width;
        x = nut.Left - 8;
    }

    void NapDot(string? giu)
    {
        giu ??= BoLoc.HienTai.Ma;
        _dangNap = true;
        _dot.Items.Clear();
        var tatCa = new MucDot { Ten = "Tất cả đợt" };
        _dot.Items.Add(tatCa);
        MucDot? dangMo = null;
        try
        {
            foreach (DataRow r in Phien.Goi.CacDot().Rows)
            {
                var m = new MucDot
                {
                    Ma = r.Chuoi("MaDot"),
                    Ten = "HK" + r.So("HocKi") + " " + r.Chuoi("NamHoc") + " · " + r.Chuoi("TrangThaiDot"),
                    TrangThai = r.Chuoi("TrangThaiDot"),
                    DaCongBo = r.Bit("DaCongBo"),
                    Mo = r.Ngay("NgayMoDK"),
                    Dong = r.Ngay("NgayDongDK")
                };
                _dot.Items.Add(m);
                if (m.DangMo && dangMo is null) dangMo = m;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Đợt đồ án", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        MucDot chon = dangMo ?? tatCa;
        if (giu is not null)
        {
            foreach (var item in _dot.Items)
                if (item is MucDot m && m.Ma == giu) { chon = m; break; }
        }
        _dot.SelectedItem = chon;
        BoLoc.Chon(chon);
        _dangNap = false;
    }

    void Hien(string khoa)
    {
        foreach (var nut in _nav)
        {
            var bat = (string)nut.Tag! == khoa;
            nut.BackColor = bat ? Mau.NavyNhat : Mau.Navy;
            nut.ForeColor = bat ? Mau.Vang : Color.FromArgb(214, 222, 240);
            nut.Font = bat ? Mau.ChuDam : Mau.ChuThuong;
        }
        if (!_mo.TryGetValue(khoa, out var trang))
        {
            trang = _tao[khoa]();
            trang.Dock = DockStyle.Fill;
            _mo[khoa] = trang;
        }
        _host.Controls.Clear();
        _host.Controls.Add(trang);
        try { trang.Tai(); }
        catch (Exception ex) { trang.Bao(ex.Message, false); }
        CapNhatChuong();
    }

    void CapNhatChuong()
    {
        try
        {
            var n = Phien.Goi.SoThongBaoChuaDoc();
            _chuong.Text = n > 0 ? $"Thông báo ({n})" : "Thông báo";
            _chuong.ForeColor = n > 0 ? Color.FromArgb(146, 88, 0) : Mau.Chu;
        }
        catch
        {
            _chuong.Text = "Thông báo";
        }
        XepTren();
    }

    void DoiMatKhau()
    {
        var ok = HopThoai.Mo(this, "Đổi mật khẩu",
        [
            new ONhap { Khoa = "cu", Nhan = "Mật khẩu hiện tại", Kieu = KieuO.MatKhau, BatBuoc = true },
            new ONhap { Khoa = "moi", Nhan = "Mật khẩu mới", Kieu = KieuO.MatKhau, BatBuoc = true },
            new ONhap { Khoa = "lai", Nhan = "Nhập lại mật khẩu mới", Kieu = KieuO.MatKhau, BatBuoc = true }
        ], d =>
        {
            var moi = d.Chuoi("moi");
            if (moi.Length < 6) return "Mật khẩu mới phải có ít nhất 6 ký tự.";
            if (moi != d.Chuoi("lai")) return "Mật khẩu nhập lại chưa khớp.";
            Phien.Goi.DoiMatKhau(d.Chuoi("cu"), moi);
            return null;
        });
        if (ok && _host.Controls.Count == 1 && _host.Controls[0] is Trang t)
            t.Bao("Đã đổi mật khẩu.", true);
    }

    sealed record MucNav(string Khoa, string Nhan, Func<Trang>? Tao = null, bool LaNhom = false, bool Con = false);

    static IEnumerable<MucNav> MucDieuHuong(string vaiTro)
    {
        yield return new MucNav("home", "Trang chủ", () => new TrangChuPage());
        if (vaiTro == "Sinh viên")
        {
            yield return new MucNav("detai", "Đề tài và đăng ký", () => new DeTaiSinhVienPage());
            yield return new MucNav("tiendo", "Tiến độ", () => new TienDoPage(true));
            yield return new MucNav("sp", "Nộp sản phẩm", () => new SanPhamPage(true));
            yield return new MucNav("kq", "Lịch và kết quả", () => new KetQuaPage());
        }
        else if (vaiTro == "Giảng viên")
        {
            yield return new MucNav("detai", "Đề tài của tôi", () => new DeTaiQuanLyPage(false));
            yield return new MucNav("dk", "Đăng ký cần xử lý", () => new DangKyPage(false));
            yield return new MucNav("tiendo", "Tiến độ và nhận xét", () => new TienDoPage(false));
            yield return new MucNav("sp", "Sản phẩm", () => new SanPhamPage(false));
            yield return new MucNav("dkbv", "Đủ điều kiện bảo vệ", () => new XacNhanPage());
            yield return new MucNav("cham", "Chấm bảo vệ", () => new ChamDiemPage());
            yield return new MucNav("hd", "Tải hướng dẫn", () => new TaiHuongDanPage());
        }
        else
        {
            yield return new MucNav("dm", "Danh mục", () => new DanhMucPage());
            yield return new MucNav("dot", "Đợt và công việc", () => new DotPage());
            yield return new MucNav("detai", "Đề tài", () => new DeTaiQuanLyPage(true));
            yield return new MucNav("dk", "Duyệt đăng ký", () => new DangKyPage(true));
            yield return new MucNav("hd", "Hội đồng và lịch", () => new HoiDongPage());
            yield return new MucNav("cb", "Công bố kết quả", () => new CongBoPage());
            yield return new MucNav("tk", "Thống kê", () => new ThongKePage());
            yield return new MucNav("taihd", "Tải hướng dẫn", () => new TaiHuongDanPage());
            yield return new MucNav("", "Tài khoản & nhật ký", LaNhom: true);
            yield return new MucNav("acc-gv", "Giảng viên", () => new TaiKhoanPage("gv"), Con: true);
            yield return new MucNav("acc-sv", "Sinh viên", () => new TaiKhoanPage("sv"), Con: true);
        }
        yield return new MucNav("tb", "Thông báo", () => new ThongBaoPage(vaiTro == "Trưởng bộ môn"));
    }
}
