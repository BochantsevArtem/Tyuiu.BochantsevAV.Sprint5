using System;
using System.IO;
using Tyuiu.BochantsevAV.Sprint5.Task6.V16.Lib;
namespace Tyuiu.BochantsevAV.Sprint5.Task6.V16.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void CheckLoadFromDataFileValid()
        {
            string path = Path.Combine(Path.GetTempPath(), "InPutDataFileTask6V16.txt");

            File.WriteAllText(path, "Это is just a sample строки in English.");

            DataService ds = new DataService();

            
            int expected = 6;
            int actual = ds.LoadFromDataFile(path);

            Assert.AreEqual(expected, actual);

            File.Delete(path);
        }
    }
}
