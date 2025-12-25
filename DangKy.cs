public class DangKy
{
    public string MSSV { get; set; }
    public string MaHD { get; set; }
    public bool DaHoanThanh { get; set; }

    public DangKy(string mssv, string maHD, bool daHoanThanh)
    {
        MSSV = mssv;
        MaHD = maHD;
        DaHoanThanh = daHoanThanh;
    }
    public override string ToString() => $"{MSSV}|{MaHD}|{DaHoanThanh}";
}