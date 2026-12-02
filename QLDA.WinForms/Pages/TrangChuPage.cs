namespace QLDA.WinForms;

sealed class TrangChuPage : Trang
{
    readonly FlowLayoutPanel _the = new()
    {
        Dock = DockStyle.Fill,
        WrapContents = true,
        FlowDirection = FlowDirection.LeftToRight,
        AutoScroll = true,
        BackColor = Mau.Nen,
        Margin = new Padding(0),
        Padding = new Padding(0, 4, 0, 0)
    };
    readonly DataGridView _luoi = Luoi.Tao();

    public TrangChuPage()
    {
        var nguoi = Phien.Toi;
        DatTieuDe("Trang chủ", $"{nguoi.HoTen}  ·  {nguoi.VaiTro}");
        var viec = new Label
        {
            Text = nguoi.LaSinhVien ? "Công việc của đồ án" : nguoi.LaGiangVien ? "Báo cáo chờ nhận xét" : "Tình hình các đợt",
            Font = Mau.ChuMuc,
            ForeColor = Mau.Chu,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.BottomLeft,
            Margin = new Padding(0)
        };
        var vien = new Panel { Dock = DockStyle.Fill, BackColor = Mau.Trang, Padding = new Padding(1), Margin = new Padding(0, 8, 0, 0) };
        vien.Controls.Add(_luoi);
        var bang = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = Mau.Nen
        };
        bang.RowStyles.Add(new RowStyle(SizeType.Absolute, 132));
        bang.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
        bang.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        bang.Controls.Add(_the, 0, 0);
        bang.Controls.Add(viec, 0, 1);
        bang.Controls.Add(vien, 0, 2);
        Than.Controls.Add(bang);
    }

    public override void Tai()
    {
        Chay(() =>
        {
            var (the, viec) = Phien.Goi.TrangChu();
            _the.Controls.Clear();
            if (the.Rows.Count == 0)
                _the.Controls.Add(new Label { Text = "Chưa có số liệu cho tài khoản này.", ForeColor = Mau.Phu, AutoSize = true });
            foreach (DataRow r in the.Rows)
                _the.Controls.Add(Kit.TheSo(r.Chuoi("TieuDe"), string.IsNullOrWhiteSpace(r.Chuoi("GiaTri")) ? "—" : r.Chuoi("GiaTri")));

            var cot = viec.Columns.Cast<DataColumn>()
                .Select(c => new Cot(c.ColumnName, c.ColumnName, Rong(c.ColumnName), Gian(c.ColumnName)))
                .ToArray();
            Luoi.Gan(_luoi, viec, cot);
        });
    }

    static int Rong(string ten) => ten switch
    {
        "Đợt đồ án" => 320,
        "Trạng thái" => 120,
        "SV hiệu lực" => 130,
        "Chờ duyệt" => 120,
        "Đã duyệt" => 110,
        "Buổi bảo vệ" => 130,
        "Kết quả" => 130,
        var t when t.Contains("Đề tài") || t.Contains("Công việc") => 300,
        _ => Math.Max(120, ten.Length * 12)
    };

    static bool Gian(string ten) => ten.Contains("Đề tài") || ten == "Đợt đồ án";
}
