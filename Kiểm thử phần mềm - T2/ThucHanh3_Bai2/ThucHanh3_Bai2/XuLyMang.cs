using System;
using System.Collections.Generic;

namespace ThucHanh3_Bai2
{
    public class XuLyMang
    {
        public static int[] SapXep(int[] arr, bool tangDan)
        {
            if (arr == null) throw new ArgumentNullException("arr");

            int[] result = (int[])arr.Clone();
            Array.Sort(result);

            if (!tangDan)
            {
                Array.Reverse(result);
            }

            return result;
        }

        public static int[] ChenPhanTu(int[] arr, int x, bool tangDan)
        {
            if (arr == null) throw new ArgumentNullException("arr");

            List<int> list = new List<int>(arr);
            list.Add(x);

            int[] result = list.ToArray();
            return SapXep(result, tangDan);
        }
    }
}