using NUnit.Framework;
using GiaiPhuongTrinhBacHai;

namespace TestGPTBH
{
    [TestFixture]
    public class TestGPTBH_Class
    {
        private GPTBH _solver;

        [SetUp]
        public void Setup()
        {
            _solver = new GPTBH();
        }

        [Test]
        public void Test_PhuongTrinh_VoNghiem()
        {
            // Phương trình: 1x^2 + 0x + 1 = 0 -> Delta = -4 (Vô nghiệm)
            string ketQua = _solver.Solve(1, 0, 1);
            Assert.AreEqual("Vo nghiem", ketQua);
        }

        [Test] 
        public void Test_PhuongTrinh_NghiemKep()
        {
            string ketQua = _solver.Solve(1, -2, 1);
            Assert.AreEqual("Nghiem kep x = 1", ketQua);
        }

        [Test] 
        public void Test_KhongPhai_PTBacHai()
        {
            string ketQua = _solver.Solve(0, 4, 5);
            Assert.AreEqual("Day khong phai la phuong trinh bac hai", ketQua);
        }

        [Test] 
        public void Test_CoTinhLamSai_DeRaMauDo()
        {
            string ketQuaThucTe = _solver.Solve(1, -3, 2);
            Assert.AreEqual("Vo nghiem", ketQuaThucTe);
        }
    }
}