using System;

namespace Buoi04_CayNhiPhan
{
    static class B3C6
    {
        public static void DuyetCay(Node root)
        {
            if (root != null)
            {
                Console.Write(root.Info + " ");
                DuyetCay(root.Left);
                DuyetCay(root.Right);
            }
        }

        public static void Run()
        {
            Console.WriteLine("--- BÀI 3: HIỂN THỊ GIÁ TRỊ CÁC NÚT (Duyệt NLR) ---");
            Node root = hamhotro.TaoCayMau();
            Console.Write("Danh sách các nút: ");
            DuyetCay(root);
            Console.WriteLine();
        }
    }
}
