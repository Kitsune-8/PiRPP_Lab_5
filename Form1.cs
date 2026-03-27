using System;
using System.Windows.Forms;

namespace PiRPP_Lab5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Обработчик для Задачи 1: Книжная полка
        private void btnCreateMyBook_Click(object sender, EventArgs e)
        {
            Book myBook = new Book();

            // Установка значения полей
            myBook.title = "Война и мир";
            myBook.author = "Лев Толстой";
            myBook.year = 1869;

            // Вывод информации
            txtBookResult.Text = "Объект myBook \r\n";
            txtBookResult.Text += myBook.GetInfo() + "\r\n\r\n";

            // Создание второго объекта unknownBook с значениями по умолчанию
            Book unknownBook = new Book();

            txtBookResult.Text += "Объект unknownBook \r\n";
            txtBookResult.Text += unknownBook.GetInfo();
        }

        // Обработчик для Задачи 2: Умный счетчик
        private void btnCreateVisitors_Click(object sender, EventArgs e)
        {
            // Очищение результата
            txtVisitorResult.Clear();

            Visitor visitor1 = new Visitor("Анна");
            Visitor visitor2 = new Visitor("Борис");
            Visitor visitor3 = new Visitor("Виктор");

            // Вывод информации о каждом посетителе
            txtVisitorResult.Text += "Созданные посетители: \r\n";
            txtVisitorResult.Text += visitor1.PrintInfo() + "\r\n";
            txtVisitorResult.Text += visitor2.PrintInfo() + "\r\n";
            txtVisitorResult.Text += visitor3.PrintInfo() + "\r\n\r\n";

            // Вывод общеего количества созданных посетителей
            txtVisitorResult.Text += Visitor.ShowTotalVisitors();
        }
    }
}