using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace QuanLyCTXH
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.Unicode;
            Console.InputEncoding = Encoding.Unicode;

            QuanLyHeThong ql = new QuanLyHeThong();
            int chon = -1;

            do
            {
                Console.Clear();
                Console.WriteLine("=== MENU QUẢN LÝ CÔNG TÁC XÃ HỘI ===");
                Console.WriteLine("1. Thêm Sinh Viên");
                Console.WriteLine("2. Thêm Hoạt Động");
                Console.WriteLine("3. Đăng ký tham gia CTXH");
                Console.WriteLine("4. Quản lý Hoạt Động (Xem/Sửa/Xóa)"); // Đổi tên cho hợp lý
                Console.WriteLine("5. Tìm kiếm Sinh Viên");
                Console.WriteLine("6. Báo cáo Tổng kết (Đạt/Không Đạt)");
                Console.WriteLine("7. Lưu dữ liệu");
                Console.WriteLine("0. Thoát");
                Console.Write("Chọn: ");

                if (int.TryParse(Console.ReadLine(), out chon))
                {
                    switch (chon)
                    {
                        case 1: ql.ThemSinhVien(); break;
                        case 2: ql.ThemHoatDong(); break;
                        case 3: ql.DangKyHoatDong(); break;

                        // --- THAY ĐỔI Ở ĐÂY ---
                        case 4: ql.MenuQuanLyHoatDong(); break;
                        // ---------------------

                        case 5: ql.TimKiemSinhVien(); break;
                        case 6: ql.BaoCaoTongHop(); break;
                        case 7: ql.SaveData(); break;
                        case 0: break;
                        default: Console.WriteLine("Sai chức năng!"); break;
                    }
                }

                if (chon != 0 && chon != 4)
                {
                    Console.WriteLine("\nẤn phím bất kỳ để tiếp tục...");
                    Console.ReadKey();
                }

            } while (chon != 0);
        }
    }
}