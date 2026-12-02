namespace QLDA.Data;

public sealed class LoiUngDung : Exception
{
    public int SoLoi { get; }
    public bool LaNghiepVu { get; }

    public LoiUngDung(string message, int soLoi = 0, bool laNghiepVu = true) : base(message)
    {
        SoLoi = soLoi;
        LaNghiepVu = laNghiepVu;
    }
}
