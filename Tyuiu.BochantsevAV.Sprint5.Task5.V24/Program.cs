using System;
using System.IO;
using Tyuiu.BochantsevAV.Sprint5.Task5.V24.Lib;
namespace Tyuiu.BochantsevAV.Sprint5.Task5.V24
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.Title = "Спринт #5 | Выполнил: Бочанцев А.В. | ИИПб-26-1";

            Console.WriteLine("******************************************************************************");
            Console.WriteLine("* Спринт #5                                                                  *");
            Console.WriteLine("* Тема: Чтение данных из текстового файла                                    *");
            Console.WriteLine("* Задание #5                                                                 *");
            Console.WriteLine("* Вариант #24                                                                *");
            Console.WriteLine("* Выполнил: Бочанцев Артем Викторович | ИИПб-26-1                            *");
            Console.WriteLine("******************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                   *");
            Console.WriteLine("* Дан файл C: DataSprint5 InPutDataFileTask5V24.txt, в котором есть          *");
            Console.WriteLine("* набор значений. Найти сумму всех двузначных целых чисел в файле.           *");
            Console.WriteLine("* Полученный результат вывести на консоль.                                   *");
            Console.WriteLine("* У вещественных значений округлить до трёх знаков после запятой.            *");
            Console.WriteLine("******************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                           *");
            Console.WriteLine("******************************************************************************");

            string path = Path.Combine("C:\\", "DataSprint5", "InPutDataFileTask5V24.txt");

            Console.WriteLine("Файл: " + path);
            Console.WriteLine(File.ReadAllText(path));

            Console.WriteLine("******************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                                 *");
            Console.WriteLine("******************************************************************************");

            DataService ds = new DataService();
            double res = ds.LoadFromDataFile(path);

            Console.WriteLine("Сумма двузначных целых чисел: " + res);

            Console.ReadKey();

        }
    }
}
