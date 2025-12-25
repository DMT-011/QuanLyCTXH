public class QuanLyHeThong
{
    private List<SinhVien> dsSinhVien = new List<SinhVien>();
    private List<HoatDong> dsHoatDong = new List<HoatDong>();
    private List<DangKy> dsDangKy = new List<DangKy>();

    private const string FILE_SV = "sinhvien.txt";
    private const string FILE_HD = "hoatdong.txt";
    private const string FILE_DK = "dangky.txt";

    public QuanLyHeThong()
    {
        LoadData();
    }

    public void LoadData()
    {
        try
        {
            if (File.Exists(FILE_SV))
            {
                foreach (var line in File.ReadAllLines(FILE_SV))
                {
                    var parts = line.Split('|');
                    if (parts.Length >= 3) dsSinhVien.Add(new SinhVien(parts[0], parts[1], parts[2]));
                }
            }
            if (File.Exists(FILE_HD))
            {
                foreach (var line in File.ReadAllLines(FILE_HD))
                {
                    var parts = line.Split('|');
                    if (parts.Length >= 5) dsHoatDong.Add(new HoatDong(parts[0], parts[1], parts[2], parts[3], int.Parse(parts[4])));
                }
            }
            if (File.Exists(FILE_DK))
            {
                foreach (var line in File.ReadAllLines(FILE_DK))
                {
                    var parts = line.Split('|');
                    if (parts.Length >= 3) dsDangKy.Add(new DangKy(parts[0], parts[1], bool.Parse(parts[2])));
                }
            }
        }
        catch { }
    }

    public void SaveData()
    {
        try
        {
            File.WriteAllLines(FILE_SV, dsSinhVien.Select(x => x.ToString()));
            File.WriteAllLines(FILE_HD, dsHoatDong.Select(x => x.ToString()));
            File.WriteAllLines(FILE_DK, dsDangKy.Select(x => x.ToString()));
            Console.WriteLine(">> Đã lưu dữ liệu thành công!");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Lỗi ghi file: " + ex.Message);
        }
    }

    public void ThemSinhVien()
    {
        Console.Write("Nhập MSSV: "); string id = Console.ReadLine();
        if (dsSinhVien.Any(x => x.MSSV == id)) { Console.WriteLine("MSSV đã tồn tại!"); return; }
        Console.Write("Nhập Họ Tên: "); string ten = Console.ReadLine();
        Console.Write("Nhập Lớp: "); string lop = Console.ReadLine();
        dsSinhVien.Add(new SinhVien(id, ten, lop));
        Console.WriteLine("Thêm thành công!");
    }

    public void ThemHoatDong()
    {
        Console.Write("Nhập Mã HĐ: "); string id = Console.ReadLine();
        if (dsHoatDong.Any(x => x.MaHD == id)) { Console.WriteLine("Mã HĐ đã tồn tại!"); return; }
        Console.Write("Nhập Tên HĐ: "); string ten = Console.ReadLine();
        Console.Write("Nhập Loại HĐ (vd: Hiến máu, Tình nguyện): "); string loai = Console.ReadLine();
        Console.Write("Nhập Nơi công tác: "); string noi = Console.ReadLine();
        Console.Write("Nhập Số ngày công tác: ");
        int ngay;
        if (!int.TryParse(Console.ReadLine(), out ngay)) { ngay = 0; }

        dsHoatDong.Add(new HoatDong(id, ten, loai, noi, ngay));
        Console.WriteLine("Thêm hoạt động thành công!");
    }

    public void DangKyHoatDong()
    {
        Console.Write("Nhập MSSV đăng ký: "); string mssv = Console.ReadLine();
        if (!dsSinhVien.Any(x => x.MSSV == mssv)) { Console.WriteLine("Không tìm thấy SV!"); return; }

        Console.WriteLine("\n--- DANH SÁCH HOẠT ĐỘNG ---");
        XuatDsHoatDong();

        Console.Write("Nhập Mã HĐ muốn chọn: "); string mahd = Console.ReadLine();
        if (!dsHoatDong.Any(x => x.MaHD == mahd)) { Console.WriteLine("Không tìm thấy HĐ!"); return; }

        if (dsDangKy.Any(x => x.MSSV == mssv && x.MaHD == mahd))
        {
            Console.WriteLine("Sinh viên đã đăng ký hoạt động này rồi!");
            return;
        }

        dsDangKy.Add(new DangKy(mssv, mahd, true));
        Console.WriteLine("Đăng ký thành công!");
    }

    // --- CẬP NHẬT GIAO DIỆN HIỂN THỊ ---
    public void XuatDsHoatDong()
    {
        Console.WriteLine($"{"Mã HD",-10} | {"Tên Hoạt Động",-25} | {"Loại HĐ",-15} | {"Nơi CT",-15} | {"Số Ngày",-8}");
        Console.WriteLine(new string('-', 85));

        foreach (var item in dsHoatDong)
        {
            Console.WriteLine($"{item.MaHD,-10} | {item.TenHD,-25} | {item.LoaiHD,-15} | {item.NoiCongTac,-15} | {item.SoNgayCongTac,-8}");
        }
    }


    public void MenuQuanLyHoatDong()
    {
        int subChon = -1;
        do
        {
            Console.Clear();
            Console.WriteLine("=== QUẢN LÝ CHI TIẾT HOẠT ĐỘNG ===");
            // Hiện danh sách ra trước để dễ nhìn mã mà sửa/xóa
            XuatDsHoatDong();

            Console.WriteLine("\n--------------------------------");
            Console.WriteLine("1. Cập nhật thông tin Hoạt động");
            Console.WriteLine("2. Xóa Hoạt động");
            Console.WriteLine("3. Xuất danh sách ra file riêng (Export)");
            Console.WriteLine("4. Nhập danh sách từ file riêng (Import)");
            Console.WriteLine("0. Quay lại Menu chính");
            Console.Write("Mời chọn: ");

            if (int.TryParse(Console.ReadLine(), out subChon))
            {
                switch (subChon)
                {
                    case 1: CapNhatHoatDong(); break;
                    case 2: XoaHoatDong(); break;
                    case 3: XuatFileHoatDong(); break; // Mới
                    case 4: NhapFileHoatDong(); break; // Mới
                    case 0: break; // Thoát vòng lặp con, về menu chính
                    default: Console.WriteLine("Chọn sai!"); break;
                }
            }

            if (subChon != 0)
            {
                Console.WriteLine("\nẤn phím bất kỳ để tiếp tục thao tác...");
                Console.ReadKey();
            }

        } while (subChon != 0);
    }

    public void CapNhatHoatDong()
    {
        Console.Write("\nNhập Mã HĐ cần cập nhật: ");
        string id = Console.ReadLine();
        var hd = dsHoatDong.FirstOrDefault(x => x.MaHD == id);

        if (hd == null)
        {
            Console.WriteLine(">>> Lỗi: Không tìm thấy Mã HĐ này!");
            return;
        }

        Console.WriteLine($"Đang sửa hoạt động: {hd.TenHD}");
        Console.WriteLine("(Lưu ý: Nếu không muốn đổi, hãy để trống và ấn Enter)");

        // Sửa Tên
        Console.Write($"Tên mới (Cũ: {hd.TenHD}): ");
        string tenMoi = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(tenMoi)) hd.TenHD = tenMoi;

        // Sửa Loại
        Console.Write($"Loại mới (Cũ: {hd.LoaiHD}): ");
        string loaiMoi = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(loaiMoi)) hd.LoaiHD = loaiMoi;

        // Sửa Nơi CT
        Console.Write($"Nơi CT mới (Cũ: {hd.NoiCongTac}): ");
        string noiMoi = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(noiMoi)) hd.NoiCongTac = noiMoi;

        // Sửa Số ngày
        Console.Write($"Số ngày mới (Cũ: {hd.SoNgayCongTac}): ");
        string ngayString = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(ngayString) && int.TryParse(ngayString, out int ngayMoi))
        {
            hd.SoNgayCongTac = ngayMoi;
        }

        Console.WriteLine(">>> Cập nhật thành công!");
    }

    public void XoaHoatDong()
    {
        Console.Write("\nNhập Mã HĐ cần xóa: ");
        string id = Console.ReadLine();
        var hd = dsHoatDong.FirstOrDefault(x => x.MaHD == id);

        if (hd == null)
        {
            Console.WriteLine(">>> Lỗi: Không tìm thấy Mã HĐ này!");
            return;
        }

        // Confirm LOGIC
        Console.Write($">>> CẢNH BÁO: Bạn có chắc muốn xóa '{hd.TenHD}'? (Y/N): ");
        string confirm = Console.ReadLine();

        if (confirm.Equals("Y", StringComparison.OrdinalIgnoreCase) || confirm.Equals("y"))
        {
            dsHoatDong.Remove(hd);

            // (Tùy chọn) Xóa luôn các đăng ký liên quan đến HĐ này để sạch data
            dsDangKy.RemoveAll(x => x.MaHD == id);

            Console.WriteLine(">>> Đã xóa hoạt động và các đăng ký liên quan!");
        }
        else
        {
            Console.WriteLine(">>> Đã HỦY thao tác xóa.");
        }
    }

    public void XuatFileHoatDong()
    {
        Console.Write("\nNhập tên file muốn lưu (vd: ds_hoatdong_backup.txt): ");
        string fileName = Console.ReadLine();

        // Nếu người dùng quên nhập đuôi .txt thì tự thêm vào
        if (!fileName.EndsWith(".txt")) fileName += ".txt";

        try
        {
            // Ghi dữ liệu đang có ra file
            File.WriteAllLines(fileName, dsHoatDong.Select(x => x.ToString()));

            Console.WriteLine($"\n>>> Đã xuất {dsHoatDong.Count} hoạt động ra file '{fileName}' thành công!");
            Console.WriteLine($"Đường dẫn file: {Path.GetFullPath(fileName)}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($">>> Lỗi khi xuất file: {ex.Message}");
        }
    }

    public void NhapFileHoatDong()
    {
        Console.Write("\nNhập tên file muốn đọc (vd: data_import.txt): ");
        string fileName = Console.ReadLine();

        if (!File.Exists(fileName))
        {
            Console.WriteLine(">>> Lỗi: File không tồn tại!");
            return;
        }

        try
        {
            var lines = File.ReadAllLines(fileName);
            int countSuccess = 0;
            int countSkip = 0;

            foreach (var line in lines)
            {
                var parts = line.Split('|');
                // Kiểm tra cấu trúc dòng phải đủ 5 phần
                if (parts.Length >= 5)
                {
                    string id = parts[0];

                    // Kiểm tra trùng Mã HĐ, nếu trùng thì bỏ qua
                    if (!dsHoatDong.Any(x => x.MaHD == id))
                    {
                        string ten = parts[1];
                        string loai = parts[2];
                        string noi = parts[3];
                        int ngay = int.Parse(parts[4]);

                        dsHoatDong.Add(new HoatDong(id, ten, loai, noi, ngay));
                        countSuccess++;
                    }
                    else
                    {
                        countSkip++; // Đã tồn tại ID này
                    }
                }
            }

            Console.WriteLine("\n>>> Nhập dữ liệu hoàn tất!");
            Console.WriteLine($"- Thêm mới thành công: {countSuccess} HĐ");
            Console.WriteLine($"- Bỏ qua (do trùng mã): {countSkip} HĐ");
        }
        catch (Exception ex)
        {
            Console.WriteLine($">>> Lỗi khi đọc file: {ex.Message}");
            Console.WriteLine("Gợi ý: Kiểm tra lại định dạng file (ID|Tên|Loại|Nơi|SốNgày)");
        }
    }

    public void BaoCaoTongHop()
    {
        // Danh sách tạm để lưu nội dung báo cáo (phục vụ cho việc xuất file sau này)
        List<string> noiDungBaoCao = new List<string>();

        // 1. Tiêu đề
        string title = "\n=== BÁO CÁO TÌNH HÌNH CTXH CỦA SINH VIÊN ===";
        string header = string.Format("{0,-10} | {1,-25} | {2,-10} | {3,-15}", "MSSV", "Họ Tên", "Tổng Ngày", "Trạng Thái");
        string separator = new string('-', 70);

        // In ra màn hình và lưu vào bộ nhớ tạm
        Console.WriteLine(title); noiDungBaoCao.Add(title);
        Console.WriteLine(header); noiDungBaoCao.Add(header);
        Console.WriteLine(separator); noiDungBaoCao.Add(separator);

        // 2. Duyệt danh sách và tính toán
        int demDat = 0;
        int demKhongDat = 0;

        foreach (var sv in dsSinhVien)
        {
            // Logic tính tổng ngày
            var cacHoatDongDaThamGia = dsDangKy.Where(dk => dk.MSSV == sv.MSSV && dk.DaHoanThanh).ToList();
            int tongNgay = 0;

            foreach (var dk in cacHoatDongDaThamGia)
            {
                var hd = dsHoatDong.FirstOrDefault(x => x.MaHD == dk.MaHD);
                if (hd != null) tongNgay += hd.SoNgayCongTac;
            }

            // Kiểm tra điều kiện Đạt (>= 8 ngày)
            string trangThai;
            if (tongNgay >= 8)
            {
                trangThai = "ĐẠT";
                demDat++;
            }
            else
            {
                trangThai = "CHƯA ĐẠT";
                demKhongDat++;
            }

            string row = string.Format("{0,-10} | {1,-25} | {2,-10} | {3,-15}", sv.MSSV, sv.HoTen, tongNgay, trangThai);

            Console.WriteLine(row);
            noiDungBaoCao.Add(row);
        }

        // 3. Phần Log Thống kê (Footer)
        string separator2 = new string('=', 70);
        string summaryTitle = "--- THỐNG KÊ TỔNG QUAN ---";
        string sumTotal = $"Tổng số sinh viên: {dsSinhVien.Count}";
        string sumDat = $"Số lượng ĐẠT:      {demDat} ({(dsSinhVien.Count > 0 ? (demDat * 100 / dsSinhVien.Count) : 0)}%)";
        string sumKoDat = $"Số lượng CHƯA ĐẠT: {demKhongDat}";

        // In thống kê
        Console.WriteLine(separator2); noiDungBaoCao.Add(separator2);
        Console.WriteLine(summaryTitle); noiDungBaoCao.Add(summaryTitle);
        Console.WriteLine(sumTotal); noiDungBaoCao.Add(sumTotal);
        Console.WriteLine(sumDat); noiDungBaoCao.Add(sumDat);
        Console.WriteLine(sumKoDat); noiDungBaoCao.Add(sumKoDat);
        Console.WriteLine(separator2); noiDungBaoCao.Add(separator2);

        // 4. Option Xuất File Báo Cáo
        Console.WriteLine("\n[Option] Bạn có muốn xuất báo cáo này ra file không? (Y/N)");
        Console.Write("Lựa chọn: ");
        string chon = Console.ReadLine();

        if (chon.Equals("Y", StringComparison.OrdinalIgnoreCase) || chon.Equals("y"))
        {
            Console.Write("Nhập tên file báo cáo (vd: baocao_hocky1.txt): ");
            string path = Console.ReadLine();
            if (!path.EndsWith(".txt")) path += ".txt";

            try
            {
                File.WriteAllLines(path, noiDungBaoCao);
                Console.WriteLine($"\n>>> Đã xuất báo cáo thành công ra file: {path}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($">>> Lỗi xuất file: {ex.Message}");
            }
        }
    }

    public void TimKiemSinhVien()
    {
        Console.Write("Nhập tên hoặc MSSV: ");
        string kw = Console.ReadLine().ToLower();
        var kq = dsSinhVien.Where(x => x.HoTen.ToLower().Contains(kw) || x.MSSV.Contains(kw)).ToList();
        Console.WriteLine($"Tìm thấy {kq.Count} kết quả:");
        foreach (var s in kq) Console.WriteLine($"- {s.MSSV} | {s.HoTen} | {s.Lop}");
    }


}