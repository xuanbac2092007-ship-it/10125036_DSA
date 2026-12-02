using System;

namespace Buoi04_CayNhiPhan
{
    static class B9C6
    {
        public static int Count(Node T)
        {
            if (T == null) return 0;
            return Count(T.Left) + Count(T.Right) + 1;
        }

        public static void Run()
        {
            Console.WriteLine("--- BÀI 9 (TTH 3): ĐẾM SỐ NÚT TRÊN CÂY ---");
            Node root = hamhotro.TaoCayMau();
            Console.WriteLine("Tổng số nút trên cây: " + Count(root));
        }
    }
}
