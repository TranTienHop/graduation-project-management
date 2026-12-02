namespace QLDA.WinForms.Ui;

public enum KieuO { Chu, NhieuDong, MatKhau, Chon, Ngay, Gio, SoNguyen, SoThapPhan, Check, Tep, GhiChu }

public sealed class MucChon
{
    public object? GiaTri { get; }
    public string HienThi { get; }
    public MucChon(object? giaTri, string hienThi) { GiaTri = giaTri; HienThi = hienThi; }
    public override string ToString() => HienThi;
}

public sealed class ONhap
{
    public required string Khoa { get; init; }
    public required string Nhan { get; init; }
    public KieuO Kieu { get; init; }
    public object? GiaTri { get; init; }
    public bool BatBuoc { get; init; }
    public bool ChiDoc { get; init; }
    public bool NgayTuyChon { get; init; }
    public int Dong { get; init; } = 5;
    public decimal Min { get; init; }
    public decimal Max { get; init; } = 1000000;
    public decimal Buoc { get; init; } = 1;
    public int SoLe { get; init; }
    public List<MucChon> Muc { get; init; } = [];
}

public static class Muc
{
    public static List<MucChon> Tu(DataTable t, string ma, string ten, bool kemMa = true)
    {
        var list = new List<MucChon>();
        foreach (DataRow r in t.Rows)
        {
            var id = Convert.ToString(r[ma]) ?? "";
            var label = r[ten] == DBNull.Value ? id : Convert.ToString(r[ten]) ?? id;
            list.Add(new MucChon(id, kemMa && !string.Equals(label, id, StringComparison.Ordinal) ? $"{id} — {label}" : label));
        }
        return list;
    }

    public static List<MucChon> CoDinh(params string[] muc) => muc.Select(s => new MucChon(s, s)).ToList();
}

public static class GiaTriMo
{
    public static string Chuoi(this IReadOnlyDictionary<string, object?> d, string k) =>
        d.TryGetValue(k, out var v) && v is string s ? s.Trim() : "";

    public static string? Opt(this IReadOnlyDictionary<string, object?> d, string k)
    {
        var s = d.Chuoi(k);
        return s.Length == 0 ? null : s;
    }

    public static string Ma(this IReadOnlyDictionary<string, object?> d, string k)
    {
        if (!d.TryGetValue(k, out var v) || v is null) return "";
        return Convert.ToString(v)?.Trim() ?? "";
    }

    public static string? MaOpt(this IReadOnlyDictionary<string, object?> d, string k)
    {
        var s = d.Ma(k);
        return s.Length == 0 ? null : s;
    }

    public static bool Bit(this IReadOnlyDictionary<string, object?> d, string k) =>
        d.TryGetValue(k, out var v) && v is true;

    public static int So(this IReadOnlyDictionary<string, object?> d, string k) =>
        d.TryGetValue(k, out var v) && v is not null ? Convert.ToInt32(v) : 0;

    public static decimal Le(this IReadOnlyDictionary<string, object?> d, string k) =>
        d.TryGetValue(k, out var v) && v is not null ? Convert.ToDecimal(v) : 0;

    public static DateTime NgayBatBuoc(this IReadOnlyDictionary<string, object?> d, string k) =>
        d.TryGetValue(k, out var v) && v is DateTime dt ? dt : DateTime.Today;

    public static DateTime? Ngay(this IReadOnlyDictionary<string, object?> d, string k) =>
        d.TryGetValue(k, out var v) ? v as DateTime? : null;

    public static TimeSpan Gio(this IReadOnlyDictionary<string, object?> d, string k) =>
        d.TryGetValue(k, out var v) && v is TimeSpan t ? t : TimeSpan.Zero;
}

public static class DongMo
{
    public static string Chuoi(this DataRow r, string c)
    {
        if (!r.Table.Columns.Contains(c) || r[c] == DBNull.Value) return "";
        return Convert.ToString(r[c]) ?? "";
    }

    public static bool Bit(this DataRow r, string c)
    {
        if (!r.Table.Columns.Contains(c) || r[c] == DBNull.Value) return false;
        return Convert.ToBoolean(r[c]);
    }

    public static int So(this DataRow r, string c)
    {
        if (!r.Table.Columns.Contains(c) || r[c] == DBNull.Value) return 0;
        return Convert.ToInt32(r[c]);
    }

    public static decimal? Le(this DataRow r, string c)
    {
        if (!r.Table.Columns.Contains(c) || r[c] == DBNull.Value) return null;
        return Convert.ToDecimal(r[c]);
    }

    public static DateTime? Ngay(this DataRow r, string c)
    {
        if (!r.Table.Columns.Contains(c) || r[c] == DBNull.Value) return null;
        return Convert.ToDateTime(r[c]);
    }
}

public static class HopThoai
{
    public static bool Hoi(IWin32Window chu, string cau) =>
        MessageBox.Show(chu, cau, "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    public static void Xem(IWin32Window chu, string tieuDe, string noiDung)
    {
        using var f = TaoForm(tieuDe, 560, 420);
        var hop = new TextBox
        {
            Dock = DockStyle.Fill,
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            BorderStyle = BorderStyle.None,
            Font = Mau.ChuThuong,
            Text = noiDung,
            BackColor = Mau.Trang
        };
        var nen = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20), BackColor = Mau.Trang };
        nen.Controls.Add(hop);
        var dong = NutDong(f);
        f.Controls.Add(nen);
        f.Controls.Add(dong);
        f.CancelButton = (Button)dong.Tag!;
        f.ShowDialog(chu);
    }

    public static bool Mo(IWin32Window chu, string tieuDe, IReadOnlyList<ONhap> oNhap, Func<IReadOnlyDictionary<string, object?>, string?> luu)
    {
        using var f = TaoForm(tieuDe, 560, Math.Min(760, 180 + oNhap.Count * 72));
        var bao = new Label
        {
            Dock = DockStyle.Fill,
            ForeColor = Mau.LoiChu,
            Font = Mau.ChuNho,
            TextAlign = ContentAlignment.MiddleLeft
        };
        var vienBao = new Panel { Dock = DockStyle.Top, Height = 40, Visible = false, BackColor = Mau.LoiNen, Padding = new Padding(12, 4, 12, 4) };
        vienBao.Controls.Add(bao);

        var bang = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            AutoScroll = true,
            Padding = new Padding(20, 8, 20, 8),
            BackColor = Mau.Trang
        };
        bang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        var dieuKhien = new Dictionary<string, Control>();
        var hang = 0;
        foreach (var o in oNhap)
        {
            if (o.Kieu == KieuO.GhiChu)
            {
                var ghi = new Label
                {
                    Text = o.Nhan,
                    AutoSize = true,
                    MaximumSize = new Size(500, 0),
                    ForeColor = Mau.Phu,
                    Font = Mau.ChuNho,
                    Margin = new Padding(0, 4, 0, 8)
                };
                ThemHang(bang, ghi, ref hang);
                continue;
            }

            if (o.Kieu != KieuO.Check)
            {
                var nhan = new Label
                {
                    Text = o.BatBuoc ? o.Nhan : o.Nhan,
                    AutoSize = true,
                    ForeColor = Mau.Phu,
                    Font = Mau.ChuNho,
                    Margin = new Padding(0, 10, 0, 4)
                };
                ThemHang(bang, nhan, ref hang);
            }

            var input = TaoO(o);
            input.Margin = new Padding(0, 0, 0, 4);
            input.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top;
            input.Width = 500;
            dieuKhien[o.Khoa] = input;
            ThemHang(bang, input, ref hang);
        }

        bang.Resize += (_, _) =>
        {
            var rong = Math.Max(200, bang.ClientSize.Width - bang.Padding.Horizontal - 8);
            foreach (Control c in bang.Controls)
            {
                if (c is NumericUpDown or DateTimePicker) c.Width = Math.Min(220, rong);
                else if (c is not Label) c.Width = rong;
            }
        };

        var chan = new Panel { Dock = DockStyle.Bottom, Height = 64, BackColor = Mau.Trang, Padding = new Padding(20, 12, 20, 12) };
        var huy = Kit.Nut("Hủy", KieuNut.Phu);
        var ok = Kit.Nut("Lưu", KieuNut.Chinh);
        huy.Anchor = AnchorStyles.Right | AnchorStyles.Top;
        ok.Anchor = AnchorStyles.Right | AnchorStyles.Top;
        chan.Controls.Add(huy);
        chan.Controls.Add(ok);
        void XepNut()
        {
            huy.Left = chan.ClientSize.Width - huy.Width - ok.Width - 28;
            ok.Left = chan.ClientSize.Width - ok.Width - 20;
            huy.Top = 14;
            ok.Top = 14;
        }
        chan.Resize += (_, _) => XepNut();
        f.Shown += (_, _) => XepNut();

        huy.Click += (_, _) => { f.DialogResult = DialogResult.Cancel; f.Close(); };
        ok.Click += (_, _) =>
        {
            var loi = Kiem(oNhap, dieuKhien);
            if (loi is not null)
            {
                bao.Text = loi;
                vienBao.Visible = true;
                return;
            }
            try
            {
                var gia = Doc(oNhap, dieuKhien);
                var tb = luu(gia);
                if (tb is not null)
                {
                    bao.Text = tb;
                    vienBao.Visible = true;
                    return;
                }
                f.DialogResult = DialogResult.OK;
                f.Close();
            }
            catch (Exception ex)
            {
                bao.Text = ex.Message;
                vienBao.Visible = true;
            }
        };

        f.Controls.Add(bang);
        f.Controls.Add(vienBao);
        f.Controls.Add(chan);
        f.AcceptButton = ok;
        f.CancelButton = huy;
        return f.ShowDialog(chu) == DialogResult.OK;
    }

    static void ThemHang(TableLayoutPanel bang, Control c, ref int hang)
    {
        bang.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        bang.Controls.Add(c, 0, hang);
        hang++;
        bang.RowCount = hang;
    }

    static Control TaoO(ONhap o)
    {
        switch (o.Kieu)
        {
            case KieuO.NhieuDong:
            {
                var t = new TextBox
                {
                    Multiline = true,
                    Height = 28 * o.Dong,
                    ScrollBars = ScrollBars.Vertical,
                    Font = Mau.ChuThuong,
                    BorderStyle = BorderStyle.FixedSingle,
                    Text = o.GiaTri as string ?? "",
                    ReadOnly = o.ChiDoc
                };
                return t;
            }
            case KieuO.MatKhau:
            case KieuO.Chu:
            {
                var t = new TextBox
                {
                    Font = Mau.ChuThuong,
                    BorderStyle = BorderStyle.FixedSingle,
                    Height = 32,
                    Text = o.GiaTri as string ?? "",
                    UseSystemPasswordChar = o.Kieu == KieuO.MatKhau,
                    ReadOnly = o.ChiDoc
                };
                return t;
            }
            case KieuO.Tep:
            {
                var hop = new Panel { Height = 32 };
                var t = new TextBox
                {
                    Font = Mau.ChuThuong,
                    BorderStyle = BorderStyle.FixedSingle,
                    Dock = DockStyle.Fill,
                    Text = o.GiaTri as string ?? ""
                };
                var b = Kit.Nut("Chọn tệp", KieuNut.Phu);
                b.Dock = DockStyle.Right;
                b.Click += (_, _) =>
                {
                    using var dlg = new OpenFileDialog { Title = "Chọn tệp" };
                    if (dlg.ShowDialog(hop) == DialogResult.OK) t.Text = dlg.FileName;
                };
                hop.Controls.Add(t);
                hop.Controls.Add(b);
                hop.Tag = t;
                return hop;
            }
            case KieuO.Chon:
            {
                var c = new ComboBox
                {
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    Font = Mau.ChuThuong,
                    Height = 32,
                    Enabled = !o.ChiDoc
                };
                c.Items.AddRange(o.Muc.Cast<object>().ToArray());
                var chon = o.Muc.FindIndex(m => Equals(m.GiaTri, o.GiaTri) || Equals(Convert.ToString(m.GiaTri), Convert.ToString(o.GiaTri)));
                if (chon >= 0) c.SelectedIndex = chon;
                else if (c.Items.Count > 0 && o.BatBuoc) c.SelectedIndex = 0;
                return c;
            }
            case KieuO.Ngay:
            {
                var d = new DateTimePicker
                {
                    Format = DateTimePickerFormat.Short,
                    Font = Mau.ChuThuong,
                    Height = 32,
                    ShowCheckBox = o.NgayTuyChon,
                    Enabled = !o.ChiDoc
                };
                if (o.GiaTri is DateTime dt)
                {
                    d.Value = dt;
                    d.Checked = true;
                }
                else if (o.NgayTuyChon) d.Checked = false;
                return d;
            }
            case KieuO.Gio:
            {
                var d = new DateTimePicker
                {
                    Format = DateTimePickerFormat.Time,
                    ShowUpDown = true,
                    Font = Mau.ChuThuong,
                    Height = 32
                };
                if (o.GiaTri is TimeSpan ts)
                    d.Value = DateTime.Today.Add(ts);
                return d;
            }
            case KieuO.SoNguyen:
            case KieuO.SoThapPhan:
            {
                var n = new NumericUpDown
                {
                    Font = Mau.ChuThuong,
                    Height = 32,
                    Minimum = o.Min,
                    Maximum = o.Max,
                    DecimalPlaces = o.Kieu == KieuO.SoNguyen ? 0 : Math.Max(o.SoLe, 1),
                    Increment = o.Kieu == KieuO.SoNguyen ? 1 : (o.Buoc == 0 ? 0.1m : o.Buoc),
                    Enabled = !o.ChiDoc,
                    ThousandsSeparator = false
                };
                if (o.GiaTri is not null) n.Value = Math.Clamp(Convert.ToDecimal(o.GiaTri), n.Minimum, n.Maximum);
                return n;
            }
            case KieuO.Check:
            {
                var c = new CheckBox
                {
                    Text = o.Nhan,
                    Font = Mau.ChuThuong,
                    AutoSize = true,
                    Checked = o.GiaTri is true,
                    Enabled = !o.ChiDoc,
                    Margin = new Padding(0, 12, 0, 4)
                };
                return c;
            }
            default:
                return new Label { Text = o.Nhan };
        }
    }

    static string? Kiem(IReadOnlyList<ONhap> ds, Dictionary<string, Control> map)
    {
        foreach (var o in ds)
        {
            if (!o.BatBuoc || o.Kieu == KieuO.GhiChu) continue;
            var v = DocMot(o, map[o.Khoa]);
            var trong = v is null || (v is string s && string.IsNullOrWhiteSpace(s));
            if (trong) return "Vui lòng nhập " + o.Nhan.TrimEnd('.') + ".";
        }
        return null;
    }

    static Dictionary<string, object?> Doc(IReadOnlyList<ONhap> ds, Dictionary<string, Control> map)
    {
        var d = new Dictionary<string, object?>();
        foreach (var o in ds)
        {
            if (o.Kieu == KieuO.GhiChu || !map.ContainsKey(o.Khoa)) continue;
            d[o.Khoa] = DocMot(o, map[o.Khoa]);
        }
        return d;
    }

    static object? DocMot(ONhap o, Control c) => o.Kieu switch
    {
        KieuO.Chu or KieuO.NhieuDong or KieuO.MatKhau => ((TextBox)c).Text,
        KieuO.Tep => ((TextBox)c.Tag!).Text,
        KieuO.Chon => (c as ComboBox)?.SelectedItem is MucChon m ? m.GiaTri : null,
        KieuO.Ngay => c is DateTimePicker d && (!d.ShowCheckBox || d.Checked) ? d.Value.Date : null,
        KieuO.Gio => c is DateTimePicker g ? g.Value.TimeOfDay : TimeSpan.Zero,
        KieuO.SoNguyen => c is NumericUpDown ni ? (int)ni.Value : 0,
        KieuO.SoThapPhan => c is NumericUpDown nd ? nd.Value : 0m,
        KieuO.Check => c is CheckBox cb && cb.Checked,
        _ => null
    };

    static Form TaoForm(string tieuDe, int rong, int cao)
    {
        var f = new Form
        {
            Text = tieuDe,
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
            ShowInTaskbar = false,
            ClientSize = new Size(rong, cao),
            Font = Mau.ChuThuong,
            BackColor = Mau.Trang
        };
        return f;
    }

    static Panel NutDong(Form f)
    {
        var chan = new Panel { Dock = DockStyle.Bottom, Height = 64, Padding = new Padding(20, 12, 20, 12) };
        var dong = Kit.Nut("Đóng", KieuNut.Phu);
        dong.Anchor = AnchorStyles.Right | AnchorStyles.Top;
        dong.Click += (_, _) => f.Close();
        chan.Controls.Add(dong);
        chan.Resize += (_, _) => { dong.Left = chan.ClientSize.Width - dong.Width - 20; dong.Top = 14; };
        chan.Tag = dong;
        return chan;
    }
}
