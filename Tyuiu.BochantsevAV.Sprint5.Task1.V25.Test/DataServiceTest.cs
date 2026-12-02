using System;
using System.IO;
using Tyuiu.BochantsevAV.Sprint5.Task1.V25.Lib;
namespace Tyuiu.BochantsevAV.Sprint5.Task1.V25.Test;

[TestClass]
public sealed class DataServiceTest
{
    [TestMethod]
    public void CheckedExistsFile()
    {
        DataService ds = new DataService();

        string path = ds.SaveToFileTextData(-5, 5);

        FileInfo fileInfo = new FileInfo(path);
        bool fileExists = fileInfo.Exists;

        bool wait = true;

        Assert.AreEqual(wait, fileExists);
    }
}
