using System;
using System.IO;
using System.Globalization;
using Tyuiu.BochantsevAV.Sprint5.Task4.V7.Lib;
namespace Tyuiu.BochantsevAV.Sprint5.Task4.V7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Спринт #5 | Выполнил: Бочанцев А.В. | ИИПБ-26-1";

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Чтение данных из текстового файла                                 *");
            Console.WriteLine("* Задание #4                                                              *");
            Console.WriteLine("* Вариант #7                                                              *");
            Console.WriteLine("* Выполнил: Бочанцев Артем Викторович | ИИПБ-26-1                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дан файл InPutDataFileTask4V7.txt с вещественным значением.             *");
            Console.WriteLine("* Прочитать значение из файла и подставить вместо X в формулу:            *");
            Console.WriteLine("* y = 1/cos(x) + x^3                                                      *");
            Console.WriteLine("* Вычислить значение и округлить до трех знаков после запятой.            *");
            Console.WriteLine("* Вывести результат на консоль.                                           *");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine();

            string path = Path.Combine(
                @"C:\DataSprint5",
                "InPutDataFileTask4V7.txt");

            Console.WriteLine("Путь к файлу:");
            Console.WriteLine(path);

            DataService ds = new DataService();

            double result = ds.LoadFromDataFile(path);

            Console.WriteLine();
            Console.WriteLine("Результат:");
            Console.WriteLine("y = " + result.ToString(
                "F3",
                CultureInfo.GetCultureInfo("ru-RU")));

            Console.ReadKey();
        }
    }
}
