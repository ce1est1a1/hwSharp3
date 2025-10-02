using System;

namespace Tumakov
{
    class TumakovCode
    {
        static void Main()
        {
            // ----------------------------
            // ЗАДАНИЕ 4.1
            // ----------------------------
            {
                Console.WriteLine("\n4.1)");
                Console.Write("ВВедите номер дня(1–365): ");
                if (!int.TryParse(Console.ReadLine(), out int day))
                {
                    Console.WriteLine("Ошибка ввода");
                    return;
                }

                int[] days = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
                string[] months = {"января", "февраля", "марта", "апреля", "мая", "июня",
                            "июля", "августа", "сентября", "октября", "ноября", "декабря"};

                int m = 0;
                while (day > days[m]) { day -= days[m]; m++; }

                Console.WriteLine($"{day} {months[m]}");
            }
            // ----------------------------
            // ЗАДАНИЕ 4.2
            // ----------------------------
            {
                Console.WriteLine("\n4.2)");
                Console.Write("Введите номер дня(1–365): ");
                if (!int.TryParse(Console.ReadLine(), out int day) || day < 1 || day > 365)
                {
                    Console.WriteLine("Ошибка ввода");
                    return;
                }

                int[] days = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
                string[] months = {"января", "февраля", "марта", "апреля", "мая", "июня",
                            "июля", "августа", "сентября", "октября", "ноября", "декабря"};

                int m = 0;
                while (day > days[m]) { day -= days[m]; m++; }

                Console.WriteLine($"{day} {months[m]}");
            }
            // ----------------------------
            // ЗАДАНИЕ 4.1(високосный)
            // ----------------------------
            {
                Console.WriteLine("\n4.1 with exception");
                Console.Write("Год: ");
                int.TryParse(Console.ReadLine(), out int year);
                Console.Write("День: ");
                int.TryParse(Console.ReadLine(), out int day);

                bool leap = (year % 4 == 0 && year % 100 != 0) || (year % 400 == 0);
                int[] days = { 31, leap ? 29 : 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
                string[] months = {"января","февраля","марта","апреля","мая","июня",
                            "июля","августа","сентября","октября","ноября","декабря"};

                if (day < 1 || day > (leap ? 366 : 365)) { Console.WriteLine("Ошибка ввода"); return; }

                int m = 0; while (day > days[m]) { day -= days[m]; m++; }
                Console.WriteLine($"{day} {months[m]} {year} года");
            }
        }
    }
}
