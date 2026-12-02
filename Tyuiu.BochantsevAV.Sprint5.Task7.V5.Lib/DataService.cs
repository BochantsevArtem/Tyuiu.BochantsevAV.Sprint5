using System;
using System.IO;
using System.Text.RegularExpressions;
using tyuiu.cources.programming.interfaces;
using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.BochantsevAV.Sprint5.Task7.V5.Lib
{
    public class DataService : ISprint5Task7V5
    {
        public string LoadDataAndSave(string path)
        {


            string outPath = Path.Combine(Path.GetTempPath(), "OutPutDataFileTask7V5.txt");

            string content = File.ReadAllText(path);

            
            string result = Regex.Replace(content, @"\s?[A-Za-z]+", "");

            File.WriteAllText(outPath, result);
            return result;
        }
    }
}
