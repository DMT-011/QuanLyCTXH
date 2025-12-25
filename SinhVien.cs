public class SinhVien
{
    public string MSSV { get; set; }
    public string HoTen { get; set; }
    public string Lop { get; set; }

    public SinhVien(string mssv, string hoTen, string lop)
    {
        MSSV = mssv;
        HoTen = hoTen;
        Lop = lop;
    }
    public override string ToString() => $"{MSSV}|{HoTen}|{Lop}";
}