using System;

namespace BaiTapThucHanh3
{
    class Program
    {
        static void NhapMaTran(double[,] mt, int r, int c, string tenMaTran)
        {
            Console.WriteLine("\n--- Nhap lieu cho " + tenMaTran + " (" + r + "x" + c + ") ---");
            for (int i = 0; i < r; i++)
            {
                for (int j = 0; j < c; j++)
                {
                    Console.Write("Nhap phan tu [" + i + "," + j + "]: ");
                    mt[i, j] = double.Parse(Console.ReadLine());
                }
            }
        }

        static void InMaTran(double[,] mt, int r, int c, string tenMaTran)
        {
            Console.WriteLine("\n--- " + tenMaTran + " ---");
            for (int i = 0; i < r; i++)
            {
                for (int j = 0; j < c; j++)
                {
                    Console.Write(mt[i, j] + "\t");
                }
                Console.WriteLine();
            }
        }

        static void Main(string[] args)
        {
            try
            {
                int a, c, b, d;

                MaTranToanHoc.DocHangSo(out a, out c, out b, out d);
                Console.WriteLine("Kich thuoc Ma tran 1 tu file: " + a + "x" + c);
                Console.WriteLine("Kich thuoc Ma tran 2 tu file: " + b + "x" + d);

                double[,] mt1 = new double[a, c];
                double[,] mt2 = new double[b, d];

                NhapMaTran(mt1, a, c, "MA TRAN 1");
                NhapMaTran(mt2, b, d, "MA TRAN 2");

                InMaTran(mt1, a, c, "MA TRAN 1 VUA NHAP");
                InMaTran(mt2, b, d, "MA TRAN 2 VUA NHAP");

                Console.WriteLine("\n=== THUC HIEN CAC PHEP TINH ===");

                if (a == b && c == d)
                {
                    double[,] kqCong = MaTranToanHoc.CongMaTran(mt1, mt2, a, c, b, d);
                    InMaTran(kqCong, a, c, "KET QUA: MT1 + MT2");

                    double[,] kqTru = MaTranToanHoc.TruMaTran(mt1, mt2, a, c, b, d);
                    InMaTran(kqTru, a, c, "KET QUA: MT1 - MT2");

                    double[,] kqChia = MaTranToanHoc.ChiaMaTran(mt1, mt2, a, c, b, d);
                    InMaTran(kqChia, a, c, "KET QUA: MT1 / MT2");
                }
                else
                {
                    Console.WriteLine("\n[X] Khong the Cong, Tru, Chia: Hai ma tran bi lech kich thuoc!");
                }

                if (c == b)
                {
                    double[,] kqNhan = MaTranToanHoc.NhanMaTran(mt1, mt2, a, c, b, d);
                    InMaTran(kqNhan, a, d, "KET QUA: MT1 * MT2");
                }
                else
                {
                    Console.WriteLine("\n[X] Khong the Nhan: So cot MT1 khac so dong MT2!");
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("\n[LOI 4a] Nhap sai kieu du lieu!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("\n[LOI HETHONG] " + ex.Message);
            }

            Console.WriteLine("\nBam phim Enter de thoat...");
            Console.ReadLine();
        }
    }
}