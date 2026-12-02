using System;

namespace Buoi04_CayNhiPhan
{
    static class B12C6
    {
        public static void PrintEven(Node T)
        {
            if (T != null)
            {
                if (T.Info % 2 == 0)
                {
                    Console.Write(T.Info + " ");
                }
                PrintEven(T.Left);
                PrintEven(T.Right);
            }
        }

        public static void Run()
        {
            Console.WriteLine("--- BÀI 12 (TTH 6): IN CÁC NÚT CÓ GIÁ TRỊ CHẴN ---");
            Node root = hamhotro.TaoCayMau();
            Console.Write("Nút chẵn duyệt NLR: ");
            PrintEven(root);
            Console.WriteLine();
        }
    }
}
