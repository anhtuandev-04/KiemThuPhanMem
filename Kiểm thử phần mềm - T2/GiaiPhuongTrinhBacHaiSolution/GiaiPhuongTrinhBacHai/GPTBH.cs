using System;

namespace GiaiPhuongTrinhBacHai
{
    // Thêm từ khóa 'public' để project test bên ngoài truy cập được
    public class GPTBH
    {
        // Phương thức Solve nhận vào 3 hệ số a, b, c và trả về chuỗi kết quả
        public string Solve(double a, double b, double c)
        {
            // Kiểm tra điều kiện nếu hệ số a bằng 0
            if (a == 0)
            {
                return "Day khong phai la phuong trinh bac hai";
            }

            // Tính biệt thức delta
            double delta = b * b - 4 * a * c;

            if (delta < 0)
            {
                return "Vo nghiem";
            }
            else if (delta == 0)
            {
                double x = -b / (2 * a);
                return "Nghiem kep x = " + x;
            }
            else
            {
                double x1 = (-b + Math.Sqrt(delta)) / (2 * a);
                double x2 = (-b - Math.Sqrt(delta)) / (2 * a);
                // Trả về thông báo có 2 nghiệm phân biệt để lớp test dễ so sánh
                return "Co 2 nghiem phan biet";
            }
        }
    }
}