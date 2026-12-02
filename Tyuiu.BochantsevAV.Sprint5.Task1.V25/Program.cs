using System;
using System.Globalization;
using Tyuiu.BochantsevAV.Sprint5.Task1.V25.Lib;
namespace Tyuiu.BochantsevAV.Sprint5.Task1.V25
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int startValue = -5;
            int stopValue = 5;
            int step = 1;

            DataService ds = new DataService();

            Console.Title = "Спринт #5 | Выполнил: Бочанцев А.В. | ИИПБ-26-1";

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Класс File. Запись набора данных в текстовый файл                 *");
            Console.WriteLine("* Задание #1                                                              *");
            Console.WriteLine("* Вариант #25                                                             *");
            Console.WriteLine("* Выполнил: Бочанцев Артем Викторович | ИИПБ-26-1                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дана функция:                                                           *");
            Console.WriteLine("* F(x) = 2*sin(x)/(3*x+1.2) + cos(x) - 7*x*2                             *");
            Console.WriteLine("* Произвести табулирование функции на диапазоне [-5; 5] с шагом 1.        *");
            Console.WriteLine("* При делении на ноль вернуть значение 0.                                 *");
            Console.WriteLine("* Результат сохранить в файл OutPutFileTask1.txt.                         *");
            Console.WriteLine("* Вывести результат на консоль в виде таблицы.                            *");
            Console.WriteLine("* Округлить значения до двух знаков после запятой.                        *");
            Console.WriteLine("***************************************************************************");


            Console.WriteLine();
            Console.WriteLine("ИСХОДНЫЕ ДАННЫЕ:");
            Console.WriteLine("Начальное значение: " + startValue);
            Console.WriteLine("Конечное значение: " + stopValue);
            Console.WriteLine("Шаг: " + step);

            Console.WriteLine();
            Console.WriteLine("РЕЗУЛЬТАТ:");
            Console.WriteLine("--------------------------------");

            string path = ds.SaveToFileTextData(startValue, stopValue);

            string[] lines = System.IO.File.ReadAllLines(path);

            Console.WriteLine("   x        F(x)");
            Console.WriteLine("--------------------------------");

            for (int i = 0; i < lines.Length; i++)
            {
                string[] values = lines[i].Split(';');

                if (values.Length == 2)
                {
                    Console.WriteLine("{0,5}    {1,10}",
                        values[0], values[1]);
                }
            }

            Console.WriteLine("--------------------------------");
            Console.WriteLine("Файл: " + path);
            Console.WriteLine("Создан!");

            Console.ReadKey();


        }
    }
}
