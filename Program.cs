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
                        Addition();
                        break;
                    case "2":
                        Subtraction();
                        break;
                    case "3":
                        Multiplication();
                        break;
                    case "4":
                        Division();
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

        static void Addition()
        {
            double a = ReadNumber("Введите первое число: ");
            double b = ReadNumber("Введите второе число: ");
            Console.WriteLine($"Результат: {a} + {b} = {a + b}");
        }

        static double ReadNumber(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();
                if (double.TryParse(input, out double result))
                    return result;
                Console.WriteLine("Ошибка: введите корректное число.");
            }
        }
        static void Subtraction()
        {
            double a = ReadNumber("Введите первое число: ");
            double b = ReadNumber("Введите второе число: ");
            Console.WriteLine($"Результат: {a} - {b} = {a - b}");
        }
        static void Multiplication()
        {
            double a = ReadNumber("Введите первое число: ");
            double b = ReadNumber("Введите второе число: ");
            Console.WriteLine($"Результат: {a} * {b} = {a * b}");
        }
        static void Division()
        {
            double a = ReadNumber("Введите первое число: ");
            double b = ReadNumber("Введите второе число: ");
            if (b == 0)
            {
                Console.WriteLine("Ошибка: деление на ноль невозможно.");
                return;
            }
            Console.WriteLine($"Результат: {a} / {b} = {a / b}");
        }
    }
}