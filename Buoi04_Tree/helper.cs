using System;

namespace Buoi04_CayNhiPhan
{
    public class Node
    {
        public int Info;
        public Node Left;
        public Node Right;

        public Node(int val)
        {
            Info = val;
            Left = null;
            Right = null;
        }
    }

    static class hamhotro
    {
        public static int DocSo(string thongBao, int macDinh)
        {
            Console.Write(thongBao + " (Enter = " + macDinh + "): ");
            string s = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(s)) return macDinh;
            int kq;
            if (int.TryParse(s, out kq)) return kq;
            return macDinh;
        }

        //          4
        //        /   \
        //       2     6
        //      / \   / \
        //     1   3 5   7
        public static Node TaoCayMau()
        {
            Node root = new Node(4);
            root.Left = new Node(2);
            root.Right = new Node(6);
            root.Left.Left = new Node(1);
            root.Left.Right = new Node(3);
            root.Right.Left = new Node(5);
            root.Right.Right = new Node(7);
            return root;
        }
    }
}
