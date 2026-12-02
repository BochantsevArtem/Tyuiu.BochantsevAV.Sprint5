using System.IO;
using Tyuiu.BochantsevAV.Sprint5.Task3.V17.Lib;

namespace Tyuiu.BochantsevAV.Sprint5.Task3.V17.Test
{
    [DoNotParallelize]
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void CheckedExistsFile()
        {
            DataService ds = new DataService();

            string path = ds.SaveToFileTextData(3);

            FileInfo fileInfo = new FileInfo(path);

            bool fileExists = fileInfo.Exists;
            bool wait = true;

            Assert.AreEqual(wait, fileExists);
        }

        [TestMethod]
        public void CheckedFileContent()
        {
            DataService ds = new DataService();

            string path = ds.SaveToFileTextData(3);

            double actual;

            using (BinaryReader reader = new BinaryReader(
                File.Open(path, FileMode.Open)))
            {
                actual = reader.ReadDouble();
            }

            double expected = 68.3;

            Assert.AreEqual(expected, actual, 0.001);
        }
    }
}