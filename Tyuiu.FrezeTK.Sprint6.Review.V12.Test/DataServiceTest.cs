using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.FrezeTK.Sprint6.Review.V12.Lib;

namespace Tyuiu.FrezeTK.Sprint6.Review.V12.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMatrix()
        {
            DataService ds = new DataService();

            int[,] matrix = new int[5, 5]
            {
                {  1, 2,  3, 6, 4 },
                {  2, 0, -1, 1, 5 },
                {  3, 1,  2, 6, 0 },
                { -2, 4,  1, 3, 2 },
                {  0, 5,  2, 7, 1 }
            };

            int n1 = -5;
            int n2 = 10;
            int c = 2;
            int k = 0;
            int l = 4;
            int res = ds.GetMatrix(matrix, n1, n2, c, k, l);
            int wait = 2;

            Assert.AreEqual(wait, res);
        }
    }
}