using System;
using System.IO;
using Tyuiu.BochantsevAV.Sprint5.Task3.V17.Lib;

namespace Tyuiu.BochantsevAV.Sprint5.Task3.V17
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Спринт #5 | Выполнил: Бочанцев А.В. | ИИПБ-26-1";

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Потоковый метод записи данных в бинарный файл                     *");
            Console.WriteLine("* Задание #3                                                              *");
            Console.WriteLine("* Вариант #17                                                             *");
            Console.WriteLine("* Выполнил: Бочанцев Артем Викторович | ИИПБ-26-1                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дано выражение F(x) = 2.4x^3 + 0.4x^2 - 1.4x + 4.1.                     *");
            Console.WriteLine("* Вычислить его значение при x = 3.                                       *");
            Console.WriteLine("* Результат сохранить в бинарный файл OutPutFileTask3.bin.                *");
            Console.WriteLine("* Округлить до трёх знаков после запятой.                                 *");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine();

            int x = 3;

            Console.WriteLine("Исходные данные:");
            Console.WriteLine("x = " + x);

            DataService ds = new DataService();

            string path = ds.SaveToFileTextData(x);

            double result;

            using (BinaryReader reader = new BinaryReader(
                File.Open(path, FileMode.Open)))
            {
                result = reader.ReadDouble();
            }

            Console.WriteLine();
            Console.WriteLine("Результат:");
            Console.WriteLine("F(3) = " + result.ToString("F3"));

            Console.WriteLine();
            Console.WriteLine("Файл сохранён:");
            Console.WriteLine(path);

            Console.ReadKey();
        }
    }
}
