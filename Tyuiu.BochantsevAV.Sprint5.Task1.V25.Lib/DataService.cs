using System;
using System.Globalization;
using System.IO;
using tyuiu.cources.programming.interfaces;
using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.BochantsevAV.Sprint5.Task1.V25.Lib
{
    public class DataService : ISprint5Task1V25
    {
        public string SaveToFileTextData(int startValue, int stopValue)
        {
            string path = Path.Combine(
               Path.GetTempPath(),
               "OutPutFileTask1.txt");

            string result = "";

            for (int x = startValue; x <= stopValue; x++)
            {
                double denominator = 3 * x + 1.2;
                double y;

                if (denominator == 0)
                {
                    y = 0;
                }
                else
                {
                    y = (2 * Math.Sin(x)) / denominator
                        + Math.Cos(x) - 7 * x * 2;
                }

                y = Math.Round(y, 2);

                result += x.ToString() + "\t" +
                    y.ToString("F2", CultureInfo.GetCultureInfo("ru-RU"))
                    + Environment.NewLine;
            }

            File.WriteAllText(path, result);

            return path;
        }
    }
}