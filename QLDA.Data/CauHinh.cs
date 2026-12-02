using System.Text.Json;

namespace QLDA.Data;

public sealed class CauHinh
{
    public string ConnectionString { get; set; } =
        "Server=localhost\\SQL2025;Database=QLDoAn;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=True";

    public static string DuongDan => Path.Combine(AppContext.BaseDirectory, "appsettings.json");

    public static CauHinh Tai()
    {
        try
        {
            if (!File.Exists(DuongDan)) return new CauHinh();
            using var doc = JsonDocument.Parse(File.ReadAllText(DuongDan));
            if (doc.RootElement.TryGetProperty("ConnectionString", out var p) && p.GetString() is { Length: > 0 } s)
                return new CauHinh { ConnectionString = s };
        }
        catch
        {
            // Giữ chuỗi mặc định nếu file hỏng.
        }
        return new CauHinh();
    }

    public void Luu()
    {
        var json = "{\n  \"ConnectionString\": " + JsonSerializer.Serialize(ConnectionString) + "\n}\n";
        File.WriteAllText(DuongDan, json);
    }
}
