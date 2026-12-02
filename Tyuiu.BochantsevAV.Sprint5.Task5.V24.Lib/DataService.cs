using System;
using System.IO;
using tyuiu.cources.programming.interfaces;
using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.BochantsevAV.Sprint5.Task5.V24.Lib
{
    public class DataService : ISprint5Task5V24
    {
        public double LoadFromDataFile(string path)
        {
            double sum = 0;

            using (StreamReader reader = new StreamReader(path))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] values = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                    foreach (string value in values)
                    {
                        if (double.TryParse(value, out double number))
                        {
                            
                            if ((number >= 10 && number <= 99) || (number >= -99 && number <= -10))
                            {
                                sum += number;
                            }
                        }
                    }
                }
            }

            return Math.Round(sum, 3);
        }
    }
}
