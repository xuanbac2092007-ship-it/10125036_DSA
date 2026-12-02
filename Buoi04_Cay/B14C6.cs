using System;

namespace Buoi04_CayNhiPhan
{
    static class B14C6
    {
        public static void PrintLeftSubtree(Node T)
        {
            if (T == null || T.Left == null) return;
            Console.Write("Cây con trái (LNR): ");
            DuyetInorder(T.Left);
            Console.WriteLine();
        }

        static void DuyetInorder(Node p)
        {
            if (p != null)
            {
                DuyetInorder(p.Left);
                Console.Write(p.Info + " ");
                DuyetInorder(p.Right);
            }
        }

        public static void Run()
        {
            Console.WriteLine("--- BÀI 14 (TTH 8): IN CÂY CON TRÁI CỦA GỐC (LNR) ---");
            Node root = hamhotro.TaoCayMau();
            PrintLeftSubtree(root);
        }
    }
}
