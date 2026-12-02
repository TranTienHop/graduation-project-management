using System.Globalization;

namespace QLDA.WinForms;

static class Program
{
    [STAThread]
    static void Main()
    {
        var vi = new CultureInfo("vi-VN");
        CultureInfo.DefaultThreadCurrentCulture = vi;
        CultureInfo.DefaultThreadCurrentUICulture = vi;
        ApplicationConfiguration.Initialize();
        Application.SetDefaultFont(Mau.ChuThuong);
        Application.ThreadException += (_, e) =>
            MessageBox.Show(e.Exception.Message, "Quản lý đồ án", MessageBoxButtons.OK, MessageBoxIcon.Error);

        while (true)
        {
            using var dangNhap = new FrmDangNhap();
            if (dangNhap.ShowDialog() != DialogResult.OK) break;
            using var chinh = new FrmChinh();
            chinh.ShowDialog();
            Phien.DangXuat();
            if (!chinh.DangXuat) break;
        }
    }
}
