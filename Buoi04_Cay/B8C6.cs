using System;

namespace Buoi04_CayNhiPhan
{
    static class B8C6
    {
        public static void NLR(Node root)
        {
            if (root != null)
            {
                Console.Write(root.Info + " ");
                NLR(root.Left);
                NLR(root.Right);
            }
        }

        public static void LNR(Node root)
        {
            if (root != null)
            {
                LNR(root.Left);
                Console.Write(root.Info + " ");
                LNR(root.Right);
            }
        }

        public static void LRN(Node root)
        {
            if (root != null)
            {
                LRN(root.Left);
                LRN(root.Right);
                Console.Write(root.Info + " ");
            }
        }

        public static void Run()
        {
            Console.WriteLine("--- BÀI 8: DUYỆT CÂY THEO CÁC THỨ TỰ ---");
            Node root = hamhotro.TaoCayMau();
            Console.Write("Duyệt trước (NLR): "); NLR(root); Console.WriteLine();
            Console.Write("Duyệt giữa (LNR) : "); LNR(root); Console.WriteLine();
            Console.Write("Duyệt sau (LRN)  : "); LRN(root); Console.WriteLine();
        }
    }
}
