using System;
using NUnit.Framework;
using BaiTapThucHanh3; 

namespace TestMaTran
{
    [TestFixture]
    public class TestCacPhepTinh
    {

        [Test]
        [ExpectedException(typeof(FormatException))] 
        public void Test_4a_SaiKieuDuLieu_HienMauXanh()
        {
            MaTranToanHoc.ParseDuLieu("ABC");
        }

        [Test]
        [ExpectedException(typeof(ArgumentException))] 
        public void Test_4b_KhongApDungDuocPhepTinh_HienMauXanh()
        {
            int a, c, b, d;
            MaTranToanHoc.DocHangSo(out a, out c, out b, out d);

            double[,] mt1 = new double[a, c];
            double[,] mt2 = new double[b, d];

            MaTranToanHoc.CongMaTran(mt1, mt2, a, c, b, d);
        }

        [Test]
        public void Test_4a_SaiKieuDuLieu_EpRaMauDo()
        {
            double ketQua = MaTranToanHoc.ParseDuLieu("50");
            Assert.AreEqual(100, ketQua);
        }

        [Test]
        public void Test_4b_KhongApDungDuocPhepTinh_EpRaMauDo()
        {
            int a, c, b, d;
            MaTranToanHoc.DocHangSo(out a, out c, out b, out d);

            Assert.AreEqual(99, a);
        }
    }
}