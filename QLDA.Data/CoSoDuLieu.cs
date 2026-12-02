using System.Data;
using Microsoft.Data.SqlClient;

namespace QLDA.Data;

public sealed class CoSoDuLieu
{
    public string ConnectionString { get; }
    public string? TenDangNhap { get; set; }

    public CoSoDuLieu(string connectionString) => ConnectionString = connectionString;

    public DataSet ThucThi(string sql, CommandType loai, int timeout = 120, params SqlParameter[] thamSo)
    {
        try
        {
            using var cn = new SqlConnection(ConnectionString);
            cn.Open();
            using (var dat = cn.CreateCommand())
            {
                dat.CommandText = "EXEC sp_set_session_context @key = N'TenDangNhap', @value = @ten;";
                dat.Parameters.Add(new SqlParameter("@ten", SqlDbType.VarChar, 50)
                {
                    Value = (object?)TenDangNhap ?? DBNull.Value
                });
                dat.ExecuteNonQuery();
            }

            using var cmd = cn.CreateCommand();
            cmd.CommandText = sql;
            cmd.CommandType = loai;
            cmd.CommandTimeout = timeout;
            foreach (var p in thamSo) cmd.Parameters.Add(p);

            using var da = new SqlDataAdapter(cmd);
            var ds = new DataSet();
            da.Fill(ds);
            return ds;
        }
        catch (SqlException ex)
        {
            throw Boc(ex);
        }
        catch (LoiUngDung)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new LoiUngDung("Không kết nối hoặc không thực hiện được thao tác. " + ex.Message, laNghiepVu: false);
        }
    }

    static LoiUngDung Boc(SqlException ex)
    {
        foreach (SqlError err in ex.Errors)
        {
            if (err.Number >= 50000 && !string.IsNullOrWhiteSpace(err.Message))
                return new LoiUngDung(err.Message.Trim(), err.Number);
        }

        var msg = ex.Number switch
        {
            4060 => "Không mở được cơ sở dữ liệu QLDoAn. Hãy chạy script trong thư mục Database theo thứ tự 01 đến 05.",
            18456 => "SQL Server từ chối đăng nhập. Kiểm tra chuỗi kết nối.",
            2627 or 2601 => "Dữ liệu bị trùng khóa.",
            547 => "Không thể xóa hoặc sửa vì dữ liệu đang được sử dụng.",
            515 => "Thiếu dữ liệu bắt buộc.",
            -2 => "Hết thời gian chờ máy chủ.",
            53 or 40 or 26 or -1 or 2 => "Không kết nối được SQL Server. Kiểm tra tên máy chủ trong chuỗi kết nối.",
            _ => ex.Message
        };
        return new LoiUngDung(msg, ex.Number, laNghiepVu: false);
    }
}
