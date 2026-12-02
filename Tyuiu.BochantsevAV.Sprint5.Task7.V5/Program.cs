using System;
using System.IO;
using Tyuiu.BochantsevAV.Sprint5.Task7.V5.Lib;

namespace Tyuiu.BochantsevAV.Sprint5.Task7.V5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            string path = Path.Combine(Path.GetTempPath(), "InPutDataFileTask7V5.txt");

            Console.Title = "Спринт 5 | Выполнил: Бочанцев А.В. | ИИПб-26-1";
            Console.WriteLine("****************************************************************************");
            Console.WriteLine("* Спринт #5                                                                *");
            Console.WriteLine("* Тема: Чтение и запись данных в файл                                      *");
            Console.WriteLine("* Задание #7                                                               *");
            Console.WriteLine("* Вариант #5                                                               *");
            Console.WriteLine("* Выполнил: Бочанцев Артём Викторович | ИИПб-26-1                          *");
            Console.WriteLine("****************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                 *");
            Console.WriteLine("* Дан файл C:\\DataSprint5\\InPutDataFileTask7V5.txt, в котором есть набор *");
            Console.WriteLine("* символьных данных. Удалить все латинские буквы из файла. Полученный      *");
            Console.WriteLine("* результат сохранить в файл OutPutDataFileTask7V5.txt.                    *");
            Console.WriteLine("****************************************************************************");

            Console.WriteLine("Исходный файл: " + path);

            string result = ds.LoadDataAndSave(path);

            Console.WriteLine("****************************************************************************");
            Console.WriteLine("РЕЗУЛЬТАТ:");
            Console.WriteLine(result);
            Console.WriteLine("Результат сохранён в: " + Path.Combine(Path.GetTempPath(), "OutPutDataFileTask7V5.txt"));
            Console.ReadKey();
        }
    }
}
