using System;

namespace Calculator
{
    class Program
    {
        static void Main(string[] args)
        {
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n=== Calculator ===");
                Console.WriteLine("1. Сложение");
                Console.WriteLine("2. Вычитание");
                Console.WriteLine("3. Умножение");
                Console.WriteLine("4. Деление");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите действие: ");

                string? input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        Console.WriteLine("Функция ещё не реализована");
                        break;
                    case "2":
                        Console.WriteLine("Функция ещё не реализована");
                        break;
                    case "3":
                        Console.WriteLine("Функция ещё не реализована");
                        break;
                    case "4":
                        Console.WriteLine("Функция ещё не реализована");
                        break;
                    case "0":
                        running = false;
                        Console.WriteLine("До свидания!");
                        break;
                    default:
                        Console.WriteLine("Неверный пункт меню. Попробуйте снова.");
                        break;
                }
            }
        }
    }
}