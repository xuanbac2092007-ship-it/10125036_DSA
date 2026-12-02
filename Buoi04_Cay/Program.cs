using System;
using System.Text;

namespace Buoi04_CayNhiPhan
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            if (args.Length > 0)
            {
                string chonNhanh = args[0];
                Console.WriteLine("Chọn nhanh bài: " + chonNhanh);
                ChayBai(chonNhanh);
                return;
            }

            while (true)
            {
                Console.WriteLine("\n========== MENU BÀI TẬP BUỔI 04 (CẤU TRÚC CÂY) ==========");
                Console.WriteLine("1. Bài 1: Đếm số nút trên cây");
                Console.WriteLine("2. Bài 2: Tính tổng giá trị các nút");
                Console.WriteLine("3. Bài 3: Hiển thị giá trị các nút");
                Console.WriteLine("4. Bài 4: Hiển thị các nút có giá trị chẵn");
                Console.WriteLine("5. Bài 5: Đếm các nút có giá trị chẵn");
                Console.WriteLine("6. Bài 6: Đếm số con của một nút");
                Console.WriteLine("7. Bài 7: Hiển thị các nút trên cây con trái");
                Console.WriteLine("8. Bài 8: Duyệt cây theo NLR, LNR, LRN");
                Console.WriteLine("9. Bài 9: Đếm tổng số nút (Tự thực hành)");
                Console.WriteLine("10. Bài 10: Duyệt cây 3 thứ tự (Tự thực hành)");
                Console.WriteLine("11. Bài 11: Tính tổng info toàn bộ nút (Tự thực hành)");
                Console.WriteLine("12. Bài 12: In các giá trị chẵn NLR (Tự thực hành)");
                Console.WriteLine("13. Bài 13: Đếm số nút chẵn (Tự thực hành)");
                Console.WriteLine("14. Bài 14: Hiển thị cây con trái của gốc (Tự thực hành)");
                Console.WriteLine("0. Thoát");
                Console.Write("Chọn bài: ");

                string chon = Console.ReadLine();
                Console.WriteLine();

                if (chon == "0") return;
                ChayBai(chon);

                Console.WriteLine("\nNhấn phím bất kỳ để tiếp tục...");
                Console.ReadKey(true);
                Console.Clear();
            }
        }

        static void ChayBai(string chon)
        {
            switch (chon)
            {
                case "1": B1C6.Run(); break;
                case "2": B2C6.Run(); break;
                case "3": B3C6.Run(); break;
                case "4": B4C6.Run(); break;
                case "5": B5C6.Run(); break;
                case "6": B6C6.Run(); break;
                case "7": B7C6.Run(); break;
                case "8": B8C6.Run(); break;
                case "9": B9C6.Run(); break;
                case "10": B10C6.Run(); break;
                case "11": B11C6.Run(); break;
                case "12": B12C6.Run(); break;
                case "13": B13C6.Run(); break;
                case "14": B14C6.Run(); break;
                default: Console.WriteLine("Lựa chọn không hợp lệ!"); break;
            }
        }
    }
}
