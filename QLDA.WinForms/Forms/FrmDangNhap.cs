namespace QLDA.WinForms;

sealed class FrmDangNhap : Form
{
    readonly TextBox _ten = new()
    {
        Font = Mau.ChuThuong,
        BorderStyle = BorderStyle.FixedSingle,
        PlaceholderText = "Mã giảng viên hoặc mã sinh viên"
    };
    readonly TextBox _mk = new()
    {
        Font = Mau.ChuThuong,
        BorderStyle = BorderStyle.FixedSingle,
        UseSystemPasswordChar = true,
        PlaceholderText = "Mật khẩu"
    };
    readonly CheckBox _hienMk = new()
    {
        Text = "Hiện mật khẩu",
        AutoSize = true,
        Font = Mau.ChuNho,
        ForeColor = Mau.Chu,
        BackColor = Mau.Trang,
        Cursor = Cursors.Hand
    };
    readonly Label _loi = new()
    {
        AutoSize = false,
        Height = 36,
        ForeColor = Mau.LoiChu,
        Font = Mau.ChuNho,
        TextAlign = ContentAlignment.MiddleLeft
    };

    public FrmDangNhap()
    {
        Text = "Đăng nhập - Quản lý đồ án";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(560, 560);
        BackColor = Mau.Trang;
        Font = Mau.ChuThuong;

        var dau = new Panel
        {
            Dock = DockStyle.Top,
            Height = 132,
            BackColor = Mau.Navy
        };
        var logoTruong = new PictureBox
        {
            Image = Anh.BanSao(Anh.Truong),
            SizeMode = PictureBoxSizeMode.Zoom,
            Size = new Size(78, 78),
            Location = new Point(18, 27),
            BackColor = Mau.Navy
        };
        var logoBoMon = new PictureBox
        {
            Image = Anh.BanSao(Anh.BoMon),
            SizeMode = PictureBoxSizeMode.Zoom,
            Size = new Size(78, 78),
            Location = new Point(464, 27),
            BackColor = Mau.Navy
        };
        var lbDong1 = new Label
        {
            Text = "PHÂN HIỆU TRƯỜNG ĐH GTVT TẠI TP.HCM",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 9f, FontStyle.Bold),
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(104, 22),
            Size = new Size(352, 22),
            BackColor = Mau.Navy
        };
        var lbDong2 = new Label
        {
            Text = "BỘ MÔN CÔNG NGHỆ THÔNG TIN",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 9f, FontStyle.Bold),
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(104, 46),
            Size = new Size(352, 22),
            BackColor = Mau.Navy
        };
        var lbDong3 = new Label
        {
            Text = "QUẢN LÝ ĐỒ ÁN",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 15f, FontStyle.Bold),
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(104, 74),
            Size = new Size(352, 32),
            BackColor = Mau.Navy
        };
        dau.Controls.AddRange([logoTruong, logoBoMon, lbDong1, lbDong2, lbDong3]);

        const int x = 48;
        const int w = 464;
        var than = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Mau.Trang,
            Padding = new Padding(0)
        };

        var lbTen = new Label
        {
            Text = "Tên đăng nhập",
            ForeColor = Mau.Chu,
            Font = Mau.ChuNho,
            AutoSize = true,
            Location = new Point(x, 28)
        };
        _ten.SetBounds(x, 52, w, 34);

        var lbMk = new Label
        {
            Text = "Mật khẩu",
            ForeColor = Mau.Chu,
            Font = Mau.ChuNho,
            AutoSize = true,
            Location = new Point(x, 102)
        };
        _mk.SetBounds(x, 126, w, 34);
        _hienMk.Location = new Point(x, 172);
        _hienMk.CheckedChanged += (_, _) => _mk.UseSystemPasswordChar = !_hienMk.Checked;

        _loi.SetBounds(x, 204, w, 36);

        var vao = Kit.Nut("Đăng nhập", KieuNut.Chinh);
        vao.SetBounds(x, 248, 220, 42);
        vao.AutoSize = false;

        var thoat = Kit.Nut("Thoát", KieuNut.Phu);
        thoat.SetBounds(x + 244, 248, 220, 42);
        thoat.AutoSize = false;
        thoat.Click += (_, _) => Close();

        var nhanh = new Label
        {
            Text = "",
            ForeColor = Mau.Phu,
            Font = Mau.ChuNho,
            AutoSize = true,
            Location = new Point(x, 310)
        };
        var hangNhanh = new FlowLayoutPanel
        {
            Location = new Point(x, 334),
            Size = new Size(w, 52),
            WrapContents = false,
            FlowDirection = FlowDirection.LeftToRight,
            Margin = new Padding(0),
            Padding = new Padding(0)
        };
        var btTruong = NutNhanh("Trưởng bộ môn");
        var btGiang = NutNhanh("Giảng viên");
        var btSinh = NutNhanh("Sinh viên");
        hangNhanh.Controls.AddRange([btTruong, btGiang, btSinh]);
        btTruong.Click += (_, _) => VaoNhanh("GV03");
        btGiang.Click += (_, _) => VaoNhanh("GV02");
        btSinh.Click += (_, _) => VaoNhanh("6551071031");

        vao.Click += (_, _) => DangNhap();
        AcceptButton = vao;
        CancelButton = thoat;

        than.Controls.AddRange([lbTen, _ten, lbMk, _mk, _hienMk, _loi, vao, thoat, nhanh, hangNhanh]);
        Controls.Add(than);
        Controls.Add(dau);
        Shown += (_, _) => _ten.Focus();
    }

    static Button NutNhanh(string text)
    {
        var nut = Kit.Nut(text, KieuNut.Phu);
        nut.AutoSize = true;
        nut.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        nut.MinimumSize = new Size(0, 40);
        nut.Padding = new Padding(12, 8, 12, 8);
        nut.Margin = new Padding(0, 0, 10, 0);
        nut.Font = Mau.ChuDam;
        nut.TextAlign = ContentAlignment.MiddleCenter;
        nut.UseCompatibleTextRendering = true;
        nut.AutoEllipsis = false;
        return nut;
    }

    void VaoNhanh(string tenDangNhap)
    {
        _ten.Text = tenDangNhap;
        _mk.Text = "123456";
        DangNhap();
    }

    void DangNhap()
    {
        _loi.ForeColor = Mau.LoiChu;
        if (string.IsNullOrWhiteSpace(_ten.Text) || _mk.Text.Length == 0)
        {
            _loi.Text = "Nhập tên đăng nhập và mật khẩu.";
            return;
        }
        try
        {
            UseWaitCursor = true;
            Phien.Nap(Phien.CauHinh);
            var nguoi = Phien.Goi.DangNhap(_ten.Text, _mk.Text);
            Phien.Gan(nguoi);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            _loi.Text = ex.Message;
        }
        finally
        {
            UseWaitCursor = false;
        }
    }
}
