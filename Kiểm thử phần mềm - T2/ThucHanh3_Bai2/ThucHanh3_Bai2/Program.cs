using System;

namespace ThucHanh3_Bai2
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.Write("Nhap so phan tu n cua mang: ");
                int n = int.Parse(Console.ReadLine());
                int[] arr = new int[n];

                for (int i = 0; i < n; i++)
                {
                    Console.Write("Phan tu [" + i + "]: ");
                    arr[i] = int.Parse(Console.ReadLine());
                }

                Console.Write("Sap xep tang dan (T) hay giam dan (G)? Nhap T hoac G: ");
                string luaChon = Console.ReadLine().ToUpper();
                bool tangDan = (luaChon == "T");

                int[] arrDaSapXep = XuLyMang.SapXep(arr, tangDan);
                Console.Write("Mang sau khi sap xep: ");
                foreach (int item in arrDaSapXep)
                {
                    Console.Write(item + " ");
                }
                Console.WriteLine();

                Console.Write("Nhap phan tu can chen: ");
                int x = int.Parse(Console.ReadLine());

                int[] arrSauKhiChen = XuLyMang.ChenPhanTu(arrDaSapXep, x, tangDan);
                Console.Write("Mang sau khi chen: ");
                foreach (int item in arrSauKhiChen)
                {
                    Console.Write(item + " ");
                }
                Console.WriteLine();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Loi: " + ex.Message);
            }

            Console.ReadLine();
        }
    }
}