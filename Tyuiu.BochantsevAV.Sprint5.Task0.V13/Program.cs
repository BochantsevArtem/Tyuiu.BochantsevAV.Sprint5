using System.Globalization;
using System;
using System.IO;
using Tyuiu.BochantsevAV.Sprint5.Task0.V13.Lib;
namespace Tyuiu.BochantsevAV.Sprint5.Task0.V13
{
    internal class Program

    {
        static void Main(string[] args)
        {
            int x = 5;

            DataService ds = new DataService();

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Работа с файлами                                                  *");
            Console.WriteLine("* Задание #0                                                              *");
            Console.WriteLine("* Вариант #13                                                             *");
            Console.WriteLine("* Выполнил: Бочанцев Артем Викторович | ИИПБ-26-1                         *");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine();
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine("* x = " + x);

            Console.WriteLine();
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            string res = ds.SaveToFileTextData(x);

            Console.WriteLine("* Файл: " + res);
            Console.WriteLine("* Создан!");
            Console.WriteLine("***************************************************************************");

            Console.ReadKey();
        }
    }
}
