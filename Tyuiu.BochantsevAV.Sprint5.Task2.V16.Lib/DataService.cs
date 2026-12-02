using System;
using System.IO;
using System.Text;
using tyuiu.cources.programming.interfaces;
using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.BochantsevAV.Sprint5.Task2.V16.Lib
{
    public class DataService : ISprint5Task2V16
    {
        public string SaveToFileTextData(int[,] matrix)
        {
            string path = Path.Combine(
               Path.GetTempPath(),
               "OutPutFileTask2.csv");

            StringBuilder result = new StringBuilder();

            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    if (matrix[i, j] > 0)
                    {
                        matrix[i, j] = 1;
                    }
                    else if (matrix[i, j] < 0)
                    {
                        matrix[i, j] = 0;
                    }

                    result.Append(matrix[i, j]);

                    if (j < matrix.GetLength(1) - 1)
                    {
                        result.Append(";");
                    }
                }

                result.AppendLine();
            }

            File.WriteAllText(path, result.ToString());

            return path;
        }
    }
}
