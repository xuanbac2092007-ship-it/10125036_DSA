# Buoi04_CayNhiPhan

- Họ tên: Vũ Xuân Bắc 
- MSV: 10125036
- Lớp: 124251

## Bài đã làm

### chương6

| Bài | Nội dung |
|---|---|
| 1 | Cài đặt thuật toán đếm số nút trên cây nhị phân |
| 2 | Cài đặt thuật toán tính tổng giá trị các nút trên cây nhị phân |
| 3 | Cài đặt thuật toán hiển thị giá trị các nút trên cây nhị phân |
| 4 | Cài đặt thuật toán hiển thị giá trị các nút có giá trị chẵn trên cây nhị phân |
| 5 | Cài đặt thuật toán đếm giá trị các nút có giá trị chẵn trên cây nhị phân |
| 6 | Cài đặt thuật toán đếm số con của một nút trên cây nhị phân |
| 7 | Cài đặt thuật toán hiển thị giá trị các nút trên cây con trái của cây nhị phân |
| 8 | Cài đặt thuật toán duyệt cây nhị phân theo các thứ tự (NLR, LNR, LRN) |
| 9 | Đếm tổng số nút trên cây nhị phân (Bài tự thực hành 3) |
| 10 | Duyệt cây nhị phân theo 3 thứ tự NLR, LNR, LRN (Bài tự thực hành 4) |
| 11 | Tính tổng giá trị (Info) toàn bộ các nút trên cây (Bài tự thực hành 5) |
| 12 | In ra các giá trị chẵn của cây theo thứ tự trước NLR (Bài tự thực hành 6) |
| 13 | Đếm số nút có giá trị chẵn trên cây (Bài tự thực hành 7) |
| 14 | Hiển thị các giá trị nằm trên cây con trái của gốc theo thứ tự giữa LNR (Bài tự thực hành 8) |

## Lệnh chạy

### chương6

```bash
dotnet run 1
dotnet run 2
dotnet run 3
dotnet run 4
dotnet run 5
dotnet run 6
dotnet run 7
dotnet run 8
dotnet run 9
dotnet run 10
dotnet run 11
dotnet run 12
dotnet run 13
dotnet run 14
```

## Kết quả chạy

### chương6

### bài1

```csharp
using System;

namespace Buoi04_CayNhiPhan
{
    static class B1C6
    {
        public static int DemNut(Node root)
        {
            if (root == null) return 0;
            return 1 + DemNut(root.Left) + DemNut(root.Right);
        }

        public static void Run()
        {
            Console.WriteLine("--- BÀI 1: ĐẾM SỐ NÚT TRÊN CÂY ---");
            Node root = hamhotro.TaoCayMau();
            Console.WriteLine("Số nút trên cây mẫu là: " + DemNut(root));
        }
    }
}
```

#### kết quả

```text
Chọn bài: 1
--- BÀI 1: ĐẾM SỐ NÚT TRÊN CÂY ---
Số nút trên cây mẫu là: 7
```

### bài2

```csharp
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
```

#### kết quả

```text
Chọn bài: 2
--- BÀI 2: TÍNH TỔNG GIÁ TRỊ CÁC NÚT ---
Tổng giá trị các nút là: 28
```

### bài3

```csharp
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
```

#### kết quả

```text
Chọn bài: 3
--- BÀI 3: HIỂN THỊ GIÁ TRỊ CÁC NÚT (Duyệt NLR) ---
Danh sách các nút: 4 2 1 3 6 5 7 
```

### bài4

```csharp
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
```

#### kết quả

```text
Chọn bài: 4
--- BÀI 4: HIỂN THỊ CÁC NÚT CHẴN ---
Các nút chẵn: 4 2 6 
```

### bài5

```csharp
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
```

#### kết quả

```text
Chọn bài: 5
--- BÀI 5: ĐẾM CÁC NÚT CHẴN ---
Số lượng nút chẵn là: 3
```

### bài6

```csharp
using System;

namespace Buoi04_CayNhiPhan
{
    static class B6C6
    {
        public static int DemCon(Node p)
        {
            if (p == null) return 0;
            int count = 0;
            if (p.Left != null) count++;
            if (p.Right != null) count++;
            return count;
        }

        public static void Run()
        {
            Console.WriteLine("--- BÀI 6: ĐẾM SỐ CON CỦA GỐC ---");
            Node root = hamhotro.TaoCayMau();
            Console.WriteLine("Số nút con trực tiếp của nút gốc (4) là: " + DemCon(root));
        }
    }
}
```

#### kết quả

```text
Chọn bài: 6
--- BÀI 6: ĐẾM SỐ CON CỦA GỐC ---
Số nút con trực tiếp của nút gốc (4) là: 2
```

### bài7

```csharp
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
```

#### kết quả

```text
Chọn bài: 7
--- BÀI 7: HIỂN THỊ CÂY CON TRÁI CỦA GỐC ---
Cây con trái của gốc: 2 1 3 
```

### bài8

```csharp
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
```

#### kết quả

```text
Chọn bài: 8
--- BÀI 8: DUYỆT CÂY THEO CÁC THỨ TỰ ---
Duyệt trước (NLR): 4 2 1 3 6 5 7 
Duyệt giữa (LNR) : 1 2 3 4 5 6 7 
Duyệt sau (LRN)  : 1 3 2 5 7 6 4 
```

### bài9

```csharp
using System;

namespace Buoi04_CayNhiPhan
{
    static class B9C6
    {
        public static int Count(Node T)
        {
            if (T == null) return 0;
            return Count(T.Left) + Count(T.Right) + 1;
        }

        public static void Run()
        {
            Console.WriteLine("--- BÀI 9 (TTH 3): ĐẾM SỐ NÚT TRÊN CÂY ---");
            Node root = hamhotro.TaoCayMau();
            Console.WriteLine("Tổng số nút trên cây: " + Count(root));
        }
    }
}
```

#### kết quả

```text
Chọn bài: 9
--- BÀI 9 (TTH 3): ĐẾM SỐ NÚT TRÊN CÂY ---
Tổng số nút trên cây: 7
```

### bài10

```csharp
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
```

#### kết quả

```text
Chọn bài: 10
--- BÀI 10 (TTH 4): DUYỆT CÂY 3 THỨ TỰ ---
NLR: 4 2 1 3 6 5 7 
LNR: 1 2 3 4 5 6 7 
LRN: 1 3 2 5 7 6 4 
```

### bài11

```csharp
using System;

namespace Buoi04_CayNhiPhan
{
    static class B11C6
    {
        public static long Sum(Node T)
        {
            if (T == null) return 0;
            return T.Info + Sum(T.Left) + Sum(T.Right);
        }

        public static void Run()
        {
            Console.WriteLine("--- BÀI 11 (TTH 5): TÍNH TỔNG GIÁ TRỊ TOÀN BỘ NÚT ---");
            Node root = hamhotro.TaoCayMau();
            Console.WriteLine("Tổng giá trị nút (Sum): " + Sum(root));
        }
    }
}
```

#### kết quả

```text
Chọn bài: 11
--- BÀI 11 (TTH 5): TÍNH TỔNG GIÁ TRỊ TOÀN BỘ NÚT ---
Tổng giá trị nút (Sum): 28
```

### bài12

```csharp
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
```

#### kết quả

```text
Chọn bài: 12
--- BÀI 12 (TTH 6): IN CÁC NÚT CÓ GIÁ TRỊ CHẴN ---
Nút chẵn duyệt NLR: 4 2 6 
```

### bài13

```csharp
using System;

namespace Buoi04_CayNhiPhan
{
    static class B13C6
    {
        public static int CountEven(Node T)
        {
            if (T == null) return 0;
            int check = (T.Info % 2 == 0) ? 1 : 0;
            return check + CountEven(T.Left) + CountEven(T.Right);
        }

        public static void Run()
        {
            Console.WriteLine("--- BÀI 13 (TTH 7): ĐẾM SỐ NÚT CHẴN ---");
            Node root = hamhotro.TaoCayMau();
            Console.WriteLine("Số lượng nút chẵn: " + CountEven(root));
        }
    }
}
```

#### kết quả

```text
Chọn bài: 13
--- BÀI 13 (TTH 7): ĐẾM SỐ NÚT CHẴN ---
Số lượng nút chẵn: 3
```

### bài14

```csharp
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
```

#### kết quả

```text
Chọn bài: 14
--- BÀI 14 (TTH 8): IN CÂY CON TRÁI CỦA GỐC (LNR) ---
Cây con trái (LNR): 1 2 3 
```
