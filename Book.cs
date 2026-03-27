using System;

namespace PiRPP_Lab5
{
    public class Book
    {
        public string title = "Неизвестно";
        public string author = "Неизвестен";
        public int year = 0;

        // Метод для вывода информации о книге
        public string GetInfo()
        {
            return $"«{title}», {author} ({year})";
        }
    }
}