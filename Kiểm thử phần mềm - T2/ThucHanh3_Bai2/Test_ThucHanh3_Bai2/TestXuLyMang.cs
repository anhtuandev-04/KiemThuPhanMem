using System;
using NUnit.Framework;
using ThucHanh3_Bai2;

namespace Test_ThucHanh3_Bai2
{
    [TestFixture]
    public class TestXuLyMang
    {
        [Test]
        public void Test_SapXepTangDan()
        {
            int[] input = { 4, 1, 9, 2 };
            int[] expected = { 1, 2, 4, 9 };
            int[] actual = XuLyMang.SapXep(input, true);
            Assert.AreEqual(expected, actual);
        }

        [Test]
        public void Test_SapXepGiamDan()
        {
            int[] input = { 4, 1, 9, 2 };
            int[] expected = { 9, 4, 2, 1 };
            int[] actual = XuLyMang.SapXep(input, false);
            Assert.AreEqual(expected, actual);
        }

        [Test]
        public void Test_ChenPhanTu_TangDan()
        {
            int[] input = { 1, 2, 4, 9 };
            int[] expected = { 1, 2, 4, 7, 9 };
            int[] actual = XuLyMang.ChenPhanTu(input, 7, true);
            Assert.AreEqual(expected, actual);
        }

        [Test]
        public void Test_ChenPhanTu_GiamDan()
        {
            int[] input = { 9, 4, 2, 1 };
            int[] expected = { 9, 7, 4, 2, 1 };
            int[] actual = XuLyMang.ChenPhanTu(input, 7, false);
            Assert.AreEqual(expected, actual);
        }

        [Test]
        public void Test_MangRong_VangLoi()
        {
            Assert.Throws<ArgumentNullException>(() =>
            {
                XuLyMang.SapXep(null, true);
            });
        }
    }
}