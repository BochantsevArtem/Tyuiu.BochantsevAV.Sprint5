using System.IO;
using Tyuiu.BochantsevAV.Sprint5.Task2.V16.Lib;
namespace Tyuiu.BochantsevAV.Sprint5.Task2.V16.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void CheckedExistsFile()
        {
            DataService ds = new DataService();

            int[,] matrix =
            {
                { 2, -4, -8 },
                { 3, -7, -2 },
                { 3, 8, 6 }
            };

            string path = ds.SaveToFileTextData(matrix);

            FileInfo fileInfo = new FileInfo(path);

            bool fileExists = fileInfo.Exists;
            bool wait = true;

            Assert.AreEqual(wait, fileExists);
        }

       

    
    }
}