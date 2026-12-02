using System;
using System.IO;
using Tyuiu.BochantsevAV.Sprint5.Task6.V16.Lib;
namespace Tyuiu.BochantsevAV.Sprint5.Task6.V16
{
    internal class Program
    {
        static void Main(string[] args)
        {

            DataService ds = new DataService();

            Console.Title = "Спринт #5 | Выполнил: Бочанцев А.В. | ИИПб-26-1";
            Console.WriteLine("******************************************************************************");
            Console.WriteLine("* Спринт #5                                                                  *");
            Console.WriteLine("* Тема: Обработка текстовых файлов                                           *");
            Console.WriteLine("* Задание #6                                                                 *");
            Console.WriteLine("* Вариант #16                                                                *");
            Console.WriteLine("* Выполнил: Бочанцев Артём Викторович | ИИПб-26-1                            *");
            Console.WriteLine("******************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                   *");
            Console.WriteLine("* Дан файл, в котором есть набор символьных данных. Найти количество         *");
            Console.WriteLine("* английских слов в заданной строке.                                         *");
            Console.WriteLine("******************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                           *");
            Console.WriteLine("******************************************************************************");

            string path = Path.Combine("C:\\", "DataSprint5", "InPutDataFileTask6V16.txt");

            Console.WriteLine("Файл: " + path);
            Console.WriteLine(File.ReadAllText(path));

            Console.WriteLine("******************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                                 *");
            Console.WriteLine("******************************************************************************");

            int res = ds.LoadFromDataFile(path);

            Console.WriteLine("Количество английских слов: " + res);

            Console.ReadKey();
        }
    }
}
