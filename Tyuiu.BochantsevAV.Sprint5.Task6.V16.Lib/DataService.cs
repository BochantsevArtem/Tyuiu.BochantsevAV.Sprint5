using System;
using System.IO;
using tyuiu.cources.programming.interfaces;
using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.BochantsevAV.Sprint5.Task6.V16.Lib
{
    public class DataService : ISprint5Task6V16
    {
        public int LoadFromDataFile(string path)
        {
            int count = 0;

            foreach (string line in File.ReadAllLines(path))
            {
                string[] words = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                foreach (string word in words)
                {
                    
                    string clean = word.Trim('.', ',', '!', '?', ';', ':', '"', '\'');

                    bool isEnglishWord = clean.Length > 0;

                    foreach (char c in clean)
                    {
                        if (!((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z')))
                        {
                            isEnglishWord = false;
                            break;
                        }
                    }

                    if (isEnglishWord)
                    {
                        count++;
                    }
                }
            }

            return count;
        }
    }
}
