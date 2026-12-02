using System;
using System.IO;
using Tyuiu.BochantsevAV.Sprint5.Task5.V24.Lib;
namespace Tyuiu.BochantsevAV.Sprint5.Task5.V24.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void CheckLoadFromDataFileValid()
        {
            
            string path = Path.Combine(Path.GetTempPath(), "InPutDataFileTask5V24.txt");

            string testData = "10.78 15.71 18 -7.13 4.77 6 6.73 6 4.26 -8 4 -4.88 -7 -9.56 19.01 4.56 12 13 20 -6.35";

            File.WriteAllText(path, testData);

            DataService ds = new DataService();

            
            double expected = 63;
            double actual = ds.LoadFromDataFile(path);

            Assert.AreEqual(expected, actual);

            File.Delete(path);
        }
    }
}
