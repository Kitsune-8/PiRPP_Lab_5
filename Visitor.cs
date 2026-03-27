using System;

namespace PiRPP_Lab5
{
    public class Visitor
    {
        public string name;

        // Статическое поле для подсчета общего количества посетителей
        private static int totalVisitors = 0;

        // Конструктор по умолчанию
        public Visitor()
        {
            name = "Неизвестный";
            totalVisitors++;
        }

        // Конструктор с параметром имени
        public Visitor(string visitorName)
        {
            name = visitorName;
            totalVisitors++;
        }

        // Метод для вывода информации о конкретном посетителе
        public string PrintInfo()
        {
            return $"Посетитель: {name}";
        }

        // Статический метод для вывода общего количества посетителей
        public static string ShowTotalVisitors()
        {
            return $"Всего создано посетителей: {totalVisitors}";
        }

        public static int GetTotalVisitors()
        {
            return totalVisitors;
        }
    }
}