using System;
using System.IO;
using Tyuiu.BochantsevAV.Sprint5.Task7.V5.Lib;
namespace Tyuiu.BochantsevAV.Sprint5.Task7.V5.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void LoadDataAndSave_ValidFile_ReturnsStringWithoutLatinLetters()
        {
            DataService ds = new DataService();

            string path = Path.Combine(Path.GetTempPath(), "InPutDataFileTask7V5.txt");
            File.WriteAllText(path, "Hello, Мир! Это Is My First Program.");

            string expected = ", Мир! Это    .";

            string result = ds.LoadDataAndSave(path);

            string outPath = Path.Combine(Path.GetTempPath(), "OutPutDataFileTask7V5.txt");
            string fileResult = File.ReadAllText(outPath);

            Assert.AreEqual(expected, result);
            Assert.AreEqual(expected, fileResult);
        }
    }
}