using System;

namespace Buoi04_CayNhiPhan
{
    static class B5C6
    {
        public static int DemChan(Node root)
        {
            if (root == null) return 0;
            int hienTai = (root.Info % 2 == 0) ? 1 : 0;
            return hienTai + DemChan(root.Left) + DemChan(root.Right);
        }

        public static void Run()
        {
            Console.WriteLine("--- BÀI 5: ĐẾM CÁC NÚT CHẴN ---");
            Node root = hamhotro.TaoCayMau();
            Console.WriteLine("Số lượng nút chẵn là: " + DemChan(root));
        }
    }
}
