using System;

namespace Buoi04_CayNhiPhan
{
    static class B2C6
    {
        public static int TinhTong(Node root)
        {
            if (root == null) return 0;
            return root.Info + TinhTong(root.Left) + TinhTong(root.Right);
        }

        public static void Run()
        {
            Console.WriteLine("--- BÀI 2: TÍNH TỔNG GIÁ TRỊ CÁC NÚT ---");
            Node root = hamhotro.TaoCayMau();
            Console.WriteLine("Tổng giá trị các nút là: " + TinhTong(root));
        }
    }
}
