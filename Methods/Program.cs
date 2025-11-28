using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Methods
{
    internal class Program
    {
        static void Main(string[] args)
        {
        }
        class Lab
        {
            public static void Task1()
            {
                Console.Write("Введи перше число: ");
                double num1 = Convert.ToDouble(Console.ReadLine());

                Console.Write("Введи операцію (+, -, *, /): ");
                string operation = Console.ReadLine();

                Console.Write("Введи друге число: ");
                double num2 = Convert.ToDouble(Console.ReadLine());
                double result = 0;

                if (operation == "+")
                {
                    result = num1 + num2;
                }
                else if (operation == "-")
                {
                    result = num1 - num2;
                }
                else if (operation == "*")
                {
                    result = num1 * num2;
                }
                else if (operation == "/")
                {
                    if (num2 == 0)
                    {
                        Console.WriteLine("На нуль ділити не можна");
                        return;
                    }
                    result = num1 / num2;
                }
                else
                {
                    Console.WriteLine("Невідома операція");
                    return;
                }
                Console.WriteLine("\nРезультат: " + num1 + " " + operation + " " + num2 + " = " + result);
            }
            public static void Task2()
            {
                Console.Write("Введи число: ");
                int num = Convert.ToInt32(Console.ReadLine());

                bool result = true;

                if (num < 2)
                {
                    result = false;
                }
                else if (num == 2)
                {
                    result = true;
                }
                else if (num % 2 == 0)
                {
                    result = false;
                }
                else
                {
                    for (int i = 3; i * i <= num; i = i + 2)
                    {
                        if (num % i == 0)
                        {
                            result = false;
                            break;
                        }
                    }
                }
                if (result)
                {
                    Console.WriteLine(num + " це просте число");
                }
                else
                {
                    Console.WriteLine(num + " це не просте число.");
                }
            }
            public static void Task3()
            {

                double usdToUah = 42.3;
                double eurToUah = 48.93;
                double uahToUsd = 1 / usdToUah;
                double uahToEur = 1 / eurToUah;
                double usdToEur = usdToUah / eurToUah;
                double eurToUsd = eurToUah / usdToUah;

                int choice = 0;
                double amount = 0;
                double result = 0;
                string fromCurrency = "";
                string toCurrency = "";
                Console.WriteLine("Виберіть конвертацію:");
                Console.WriteLine("1. USD у UAH");
                Console.WriteLine("2. EUR у UAH");
                Console.WriteLine("3. UAH у USD");
                Console.WriteLine("4. UAH у EUR");
                Console.WriteLine("5. USD у EUR");
                Console.WriteLine("6. EUR у USD");
                Console.Write("\nВведіть номер (1-6): ");

                choice = Convert.ToInt32(Console.ReadLine());

                Console.Write("Введіть суму: ");
                amount = Convert.ToDouble(Console.ReadLine());
                if (choice == 1)
                {
                    result = amount * usdToUah;
                    fromCurrency = "USD";
                    toCurrency = "UAH";
                }
                else if (choice == 2)
                {
                    result = amount * eurToUah;
                    fromCurrency = "EUR";
                    toCurrency = "UAH";
                }
                else if (choice == 3)
                {
                    result = amount * uahToUsd;
                    fromCurrency = "UAH";
                    toCurrency = "USD";
                }
                else if (choice == 4)
                {
                    result = amount * uahToEur;
                    fromCurrency = "UAH";
                    toCurrency = "EUR";
                }
                else if (choice == 5)
                {
                    result = amount * usdToEur;
                    fromCurrency = "USD";
                    toCurrency = "EUR";
                }
                else if (choice == 6)
                {
                    result = amount * eurToUsd;
                    fromCurrency = "EUR";
                    toCurrency = "USD";
                }
                else
                {
                    Console.WriteLine("Щось вибрали не то");
                    return;
                }

                result = Math.Round(result, 2);
                Console.WriteLine(amount + " " + fromCurrency + " = " + result + " " + toCurrency);
            }
            public static void Task4()
            {
                int min = 0;
                int max = 0;
                int[] numbers = { 44, 26, 57, 8, 28, 88, 3, 2345, 55, 83 };
                min = numbers[0];
                max = numbers[0];

                for (int i = 1; i < numbers.Length; i++)
                {
                    if (numbers[i] < min)
                    {
                        min = numbers[i];
                    }
                    if (numbers[i] > max)
                    {
                        max = numbers[i];
                    }
                }
                Console.WriteLine("\nВаш масив:");
                for (int i = 0; i < numbers.Length; i++)
                {
                    Console.Write(numbers[i] + " ");
                }
                Console.WriteLine("Найменший елемент: " + min);
                Console.WriteLine("Найбільший елемент: " + max);
            }
            public static void Task5(string text)
            {
                int vowelCount = 0;
                int consonantCount = 0;
                string lowerVowels = "аеиіоуяюєї";
                foreach (char c in text)
                {
                    if (char.IsLetter(c))
                    {
                        char lowerC = char.ToLower(c);
                        if (lowerVowels.Contains(lowerC))
                        {
                            vowelCount++;
                        }
                        else
                        {
                            consonantCount++;
                        }
                    }
                }

                Console.WriteLine("Кількість голосних: " + vowelCount);
                Console.WriteLine("Кількість приголосних: " + consonantCount);
            }
            private const double PI = Math.PI;
            public static void Task6()
            {
                Console.Write("Введіть радіус кола: ");
                string input = Console.ReadLine();
                if (double.TryParse(input, out double radius) && radius > 0)
                {
                    double area = Math.PI * Math.Pow(radius, 2);
                    double volume = (4.0 / 3.0) * Math.PI * Math.Pow(radius, 3);
                    Console.WriteLine($"Площа круга: {area:F2}");
                    Console.WriteLine($"Об'єм кулі: {volume:F2}");
                    Console.ReadLine();
                }
            }

       
        }
    }

}


