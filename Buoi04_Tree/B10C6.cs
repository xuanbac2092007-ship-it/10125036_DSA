using System;

namespace Buoi04_CayNhiPhan
{
    static class B10C6
    {
        public static void Run()
        {
            Console.WriteLine("--- BÀI 10 (TTH 4): DUYỆT CÂY 3 THỨ TỰ ---");
            Node root = hamhotro.TaoCayMau();
            Console.Write("NLR: "); B8C6.NLR(root); Console.WriteLine();
            Console.Write("LNR: "); B8C6.LNR(root); Console.WriteLine();
            Console.Write("LRN: "); B8C6.LRN(root); Console.WriteLine();
        }
    }
}
