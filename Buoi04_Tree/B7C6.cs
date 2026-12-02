using System;

namespace Buoi04_CayNhiPhan
{
    static class B7C6
    {
        public static void InConTrai(Node root)
        {
            if (root == null || root.Left == null) return;
            Console.Write("Cây con trái của gốc: ");
            InCay(root.Left);
            Console.WriteLine();
        }

        static void InCay(Node p)
        {
            if (p != null)
            {
                Console.Write(p.Info + " ");
                InCay(p.Left);
                InCay(p.Right);
            }
        }

        public static void Run()
        {
            Console.WriteLine("--- BÀI 7: HIỂN THỊ CÂY CON TRÁI CỦA GỐC ---");
            Node root = hamhotro.TaoCayMau();
            InConTrai(root);
        }
    }
}
