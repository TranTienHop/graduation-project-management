using System.Data;
using Microsoft.Data.SqlClient;

namespace QLDA.Data;

static class P
{
    public static SqlParameter Vc(string ten, string? giaTri, int kichThuoc = 50) =>
        new(ten, SqlDbType.VarChar, kichThuoc) { Value = giaTri is null ? DBNull.Value : giaTri };

    public static SqlParameter Nv(string ten, string? giaTri) =>
        new(ten, SqlDbType.NVarChar, -1) { Value = giaTri is null ? DBNull.Value : giaTri };

    public static SqlParameter So(string ten, int giaTri) =>
        new(ten, SqlDbType.Int) { Value = giaTri };

    public static SqlParameter Nho(string ten, int giaTri) =>
        new(ten, SqlDbType.TinyInt) { Value = Convert.ToByte(giaTri) };

    public static SqlParameter Bit(string ten, bool giaTri) =>
        new(ten, SqlDbType.Bit) { Value = giaTri };

    public static SqlParameter Tien(string ten, decimal giaTri) =>
        new(ten, SqlDbType.Decimal) { Precision = 4, Scale = 1, Value = giaTri };

    public static SqlParameter Ngay(string ten, DateTime? giaTri) =>
        new(ten, SqlDbType.Date) { Value = giaTri.HasValue ? giaTri.Value.Date : DBNull.Value };

    public static SqlParameter Gio(string ten, TimeSpan? giaTri) =>
        new(ten, SqlDbType.Time) { Value = giaTri.HasValue ? giaTri.Value : DBNull.Value };
}
