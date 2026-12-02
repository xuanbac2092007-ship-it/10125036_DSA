using System;

namespace Buoi04_CayNhiPhan
{
    static class B4C6
    {
        public static void InChan(Node root)
        {
            if (root != null)
            {
                if (root.Info % 2 == 0)
                {
                    Console.Write(root.Info + " ");
                }
                InChan(root.Left);
                InChan(root.Right);
            }
        }

        public static void Run()
        {
            Console.WriteLine("--- BÀI 4: HIỂN THỊ CÁC NÚT CHẴN ---");
            Node root = hamhotro.TaoCayMau();
            Console.Write("Các nút chẵn: ");
            InChan(root);
            Console.WriteLine();
        }
    }
}
