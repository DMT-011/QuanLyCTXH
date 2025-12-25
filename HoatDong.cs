public class HoatDong
{
    public string MaHD { get; set; }
    public string TenHD { get; set; }
    public string LoaiHD { get; set; }
    public string NoiCongTac { get; set; }
    public int SoNgayCongTac { get; set; }

    public HoatDong(string maHD, string tenHD, string loaiHD, string noiCongTac, int soNgay)
    {
        MaHD = maHD;
        TenHD = tenHD;
        LoaiHD = loaiHD;
        NoiCongTac = noiCongTac;
        SoNgayCongTac = soNgay;
    }
    public override string ToString() => $"{MaHD}|{TenHD}|{LoaiHD}|{NoiCongTac}|{SoNgayCongTac}";
}