using System;

namespace BaiTapSoNguyen
{
    public class SoNguyen
    {
        public int GiaTri { get; set; }

        public SoNguyen(int giatri)
        {
            GiaTri = giatri;
        }

        // Hàm kiểm tra chẵn lẻ bằng phép toán chia dư %
        public string KiemTraChanLe()
        {
            if (GiaTri % 2 == 0)
            {
                return "Chẵn";
            }
            else
            {
                return "Lẻ";
            }
        }
    }
}