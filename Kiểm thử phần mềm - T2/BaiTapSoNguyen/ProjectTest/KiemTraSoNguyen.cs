using NUnit.Framework;
using BaiTapSoNguyen; // Gọi sang project chính để lấy class SoNguyen

namespace ProjectTest
{
    [TestFixture] // Đánh dấu lớp kiểm thử
    public class KiemTraSoNguyen
    {
        [Test] // Ca kiểm thử số chẵn
        public void Test_KiemTra_SoChan()
        {
            // 1. Arrange: Khởi tạo đối tượng với số 12
            SoNguyen sn = new SoNguyen(12);

            // 2. Act: Gọi hàm xử lý logic
            string ketQuaThucTe = sn.KiemTraChanLe();

            // 3. Assert: So sánh kết quả thực tế với mong đợi ("Chẵn")
            Assert.AreEqual("Chẵn", ketQuaThucTe);
        }

        [Test] // Ca kiểm thử số lẻ
        public void Test_KiemTra_SoLe()
        {
            // 1. Arrange: Khởi tạo đối tượng với số 9
            SoNguyen sn = new SoNguyen(9);

            // 2. Act
            string ketQuaThucTe = sn.KiemTraChanLe();

            // 3. Assert: Mong đợi kết quả trả về là "Lẻ"
            Assert.AreEqual("Lẻ", ketQuaThucTe);
        }

        [Test]
        public void Test_CoTinhLamSai()
        {
            SoNguyen sn = new SoNguyen(4);

            string ketQua = sn.KiemTraChanLe();

            Assert.AreEqual("Lẻ", ketQua);
        }

        [Test]
        public void Test_KiemTra_CoTinhLamSai_RaMauDo()
        {
            SoNguyen sn = new SoNguyen(4);

            string ketQuaThucTe = sn.KiemTraChanLe();

            Assert.AreEqual("Lẻ", ketQuaThucTe);
        }
    }
}