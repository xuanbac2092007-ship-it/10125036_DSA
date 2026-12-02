using System;

namespace Buoi04_CayNhiPhan
{
    static class B13C6
    {
        public static int CountEven(Node T)
        {
            if (T == null) return 0;
            int check = (T.Info % 2 == 0) ? 1 : 0;
            return check + CountEven(T.Left) + CountEven(T.Right);
        }

        public static void Run()
        {
            Console.WriteLine("--- BÀI 13 (TTH 7): ĐẾM SỐ NÚT CHẴN ---");
            Node root = hamhotro.TaoCayMau();
            Console.WriteLine("Số lượng nút chẵn: " + CountEven(root));
        }
    }
}
