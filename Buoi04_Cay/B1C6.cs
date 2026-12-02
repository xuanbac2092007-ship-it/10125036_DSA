using System;

namespace Buoi04_CayNhiPhan
{
    static class B1C6
    {
        public static int DemNut(Node root)
        {
            if (root == null) return 0;
            return 1 + DemNut(root.Left) + DemNut(root.Right);
        }

        public static void Run()
        {
            Console.WriteLine("--- BÀI 1: ĐẾM SỐ NÚT TRÊN CÂY ---");
            Node root = hamhotro.TaoCayMau();
            Console.WriteLine("Số nút trên cây mẫu là: " + DemNut(root));
        }
    }
}
