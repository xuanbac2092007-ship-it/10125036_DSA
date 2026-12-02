using System;

namespace Buoi04_CayNhiPhan
{
    static class B11C6
    {
        public static long Sum(Node T)
        {
            if (T == null) return 0;
            return T.Info + Sum(T.Left) + Sum(T.Right);
        }

        public static void Run()
        {
            Console.WriteLine("--- BÀI 11 (TTH 5): TÍNH TỔNG GIÁ TRỊ TOÀN BỘ NÚT ---");
            Node root = hamhotro.TaoCayMau();
            Console.WriteLine("Tổng giá trị nút (Sum): " + Sum(root));
        }
    }
}
