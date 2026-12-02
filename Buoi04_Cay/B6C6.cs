using System;

namespace Buoi04_CayNhiPhan
{
    static class B6C6
    {
        public static int DemCon(Node p)
        {
            if (p == null) return 0;
            int count = 0;
            if (p.Left != null) count++;
            if (p.Right != null) count++;
            return count;
        }

        public static void Run()
        {
            Console.WriteLine("--- BÀI 6: ĐẾM SỐ CON CỦA GỐC ---");
            Node root = hamhotro.TaoCayMau();
            Console.WriteLine("Số nút con trực tiếp của nút gốc (4) là: " + DemCon(root));
        }
    }
}
