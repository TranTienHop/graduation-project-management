namespace QLDA.WinForms;

sealed class TaiHuongDanPage : Trang
{
    readonly DataGridView _luoi = Luoi.Tao();
    readonly TextBox _tim;

    public TaiHuongDanPage()
    {
        DatTieuDe("Tải hướng dẫn", "Số sinh viên đang hướng dẫn so với hạn mức, theo từng đợt.");
        ThemNut("Xuất CSV", () => Luoi.XuatCsv(FindForm()!, _luoi, "tai-huong-dan.csv"), KieuNut.Chinh);
        _tim = Kit.OTim("Tìm đợt, giảng viên...");
        _tim.TextChanged += (_, _) => Luoi.Loc(_luoi, _tim.Text);
        var thanh = new Panel { Dock = DockStyle.Top, Height = 40, BackColor = Mau.Nen };
        _tim.Location = new Point(0, 4);
        thanh.Controls.Add(_tim);
        var vien = new Panel { Dock = DockStyle.Fill, BackColor = Mau.Trang, Padding = new Padding(1) };
        vien.Controls.Add(_luoi);
        Than.Controls.Add(vien);
        Than.Controls.Add(thanh);
    }

    public override void Tai()
    {
        var gv = Phien.Toi.LaTruongBoMon ? null : Phien.Toi.MaGiangVien;
        Chay(() => Luoi.Gan(_luoi, Phien.Goi.TaiHuongDan(BoLoc.HienTai.Ma, gv),
            new Cot("HoTen", "Giảng viên", 180),
            new Cot("TenDot", "Đợt", 260, true),
            new Cot("SoSinhVienHuongDan", "SV đang hướng dẫn", 150),
            new Cot("HanMucHuongDan", "Hạn mức", 90),
            new Cot("SoDeTai", "Số đề tài", 90)));
        if (_tim.TextLength > 0) Luoi.Loc(_luoi, _tim.Text);
    }
}

sealed class SaoLuuPage : Trang
{
    readonly TextBox _duong = new() { Font = Mau.ChuThuong, BorderStyle = BorderStyle.FixedSingle, Width = 480 };

    public SaoLuuPage()
    {
        DatTieuDe("Sao lưu", "Tệp .bak được SQL Server ghi. Đường dẫn phải là thư mục mà dịch vụ SQL Server ghi được, thường là ổ đĩa trên chính máy chủ.");
        var the = new Panel { Width = 640, Height = 220, BackColor = Mau.Trang, Location = new Point(0, 8) };
        the.Paint += (_, e) =>
        {
            var r = the.ClientRectangle; r.Width -= 1; r.Height -= 1;
            using var pen = new Pen(Mau.Vien);
            e.Graphics.DrawRectangle(pen, r);
            using var g = new SolidBrush(Mau.Vang);
            e.Graphics.FillRectangle(g, 0, 0, the.Width, 4);
        };
        the.Controls.Add(new Label
        {
            Text = "Nơi lưu bản sao",
            Font = Mau.ChuDam,
            ForeColor = Mau.Chu,
            AutoSize = true,
            Location = new Point(20, 24)
        });
        _duong.Location = new Point(20, 56);
        var chon = Kit.Nut("Chọn tệp...", KieuNut.Phu);
        chon.Location = new Point(510, 52);
        chon.Click += (_, _) =>
        {
            using var dlg = new SaveFileDialog { Filter = "Bản sao SQL (*.bak)|*.bak", FileName = "QLDoAn.bak", Title = "Chọn nơi SQL Server ghi tệp" };
            if (dlg.ShowDialog(FindForm()) == DialogResult.OK) _duong.Text = dlg.FileName;
        };
        var sao = Kit.Nut("Sao lưu ngay", KieuNut.Chinh);
        sao.Location = new Point(20, 108);
        sao.Click += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(_duong.Text)) { Bao("Chọn đường dẫn tệp .bak.", false); return; }
            if (Chay(() => Phien.Goi.SaoLuu(_duong.Text.Trim()), "Đã sao lưu cơ sở dữ liệu."))
                return;
        };
        the.Controls.AddRange([_duong, chon, sao]);
        var host = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = Mau.Nen };
        host.Controls.Add(the);
        Than.Controls.Add(host);
    }
}
