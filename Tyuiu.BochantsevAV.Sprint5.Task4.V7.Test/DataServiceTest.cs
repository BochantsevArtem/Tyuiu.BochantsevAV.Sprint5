using System;
using System.IO;
using Tyuiu.BochantsevAV.Sprint5.Task4.V7.Lib;
namespace Tyuiu.BochantsevAV.Sprint5.Task4.V7.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void LoadFromDataFile()
        {
            string path = Path.Combine(
                Path.GetTempPath(),
                "InPutDataFileTask4V7.txt");

            File.WriteAllText(path, "-1.39");

            DataService ds = new DataService();

            double actual = ds.LoadFromDataFile(path);

            double expected = 2.876;

            Assert.AreEqual(expected, actual, 0.001);

            File.Delete(path);
        }
    }
}