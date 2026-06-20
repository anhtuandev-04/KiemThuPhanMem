using System;
using System.IO;

namespace BaiTapThucHanh3
{
    public class MaTranToanHoc
    {
        public static void DocHangSo(out int a, out int c, out int b, out int d)
        {
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "hangso.txt");
            string[] lines = File.ReadAllLines(filePath);
            string[] line1 = lines[0].Split(' ');
            string[] line2 = lines[1].Split(' ');

            a = int.Parse(line1[0]);
            c = int.Parse(line1[1]);
            b = int.Parse(line2[0]);
            d = int.Parse(line2[1]);
        }

        public static double ParseDuLieu(string input)
        {
            return double.Parse(input);
        }

        public static double[,] CongMaTran(double[,] mt1, double[,] mt2, int r1, int c1, int r2, int c2)
        {
            if (r1 != r2 || c1 != c2) throw new ArgumentException("Loi lech kich thuoc");
            double[,] result = new double[r1, c1];
            for (int i = 0; i < r1; i++)
                for (int j = 0; j < c1; j++)
                    result[i, j] = mt1[i, j] + mt2[i, j];
            return result;
        }

        public static double[,] TruMaTran(double[,] mt1, double[,] mt2, int r1, int c1, int r2, int c2)
        {
            if (r1 != r2 || c1 != c2) throw new ArgumentException("Loi lech kich thuoc");
            double[,] result = new double[r1, c1];
            for (int i = 0; i < r1; i++)
                for (int j = 0; j < c1; j++)
                    result[i, j] = mt1[i, j] - mt2[i, j];
            return result;
        }

        public static double[,] NhanMaTran(double[,] mt1, double[,] mt2, int r1, int c1, int r2, int c2)
        {
            if (c1 != r2) throw new ArgumentException("Loi lech kich thuoc");
            double[,] result = new double[r1, c2];
            for (int i = 0; i < r1; i++)
            {
                for (int j = 0; j < c2; j++)
                {
                    result[i, j] = 0;
                    for (int k = 0; k < c1; k++)
                    {
                        result[i, j] += mt1[i, k] * mt2[k, j];
                    }
                }
            }
            return result;
        }

        public static double[,] ChiaMaTran(double[,] mt1, double[,] mt2, int r1, int c1, int r2, int c2)
        {
            if (r1 != r2 || c1 != c2) throw new ArgumentException("Loi lech kich thuoc");
            double[,] result = new double[r1, c1];
            for (int i = 0; i < r1; i++)
                for (int j = 0; j < c1; j++)
                {
                    if (mt2[i, j] == 0) throw new DivideByZeroException("Loi chia cho 0");
                    result[i, j] = mt1[i, j] / mt2[i, j];
                }
            return result;
        }
    }
}