using System;

namespace Tumakov
{
    class TumakovCode
    {
        static void Main()
        {
            // ----------------------------
            // ЗАДАНИЕ 1
            // ----------------------------
            {
                Console.WriteLine("\n1)");
                Console.Write("Введите 10 чисел через пробел: ");

                string[] input = Console.ReadLine().Split(' ');
                int[] numbers = new int[10];

                for (int i = 0; i < 10; i++)
                {
                    if (!int.TryParse(input[i], out numbers[i]))
                    {
                        Console.WriteLine("Ошибка ввода");
                        return;
                    }
                }

                int breakIndex = -1;
                for (int i = 0; i < 9; i++)
                {
                    if (numbers[i] > numbers[i + 1])
                    {
                        breakIndex = i + 2;
                        break;
                    }
                }

                if (breakIndex == -1)
                    Console.WriteLine("Последовательность упорядочена");
                else
                    Console.WriteLine($"Нарушение на позиции: {breakIndex}");
            }

            // ----------------------------
            // ЗАДАНИЕ 2
            // ----------------------------
            {
                Console.WriteLine("\n2)");
                Console.Write("Введите номер карты (6-14): ");

                if (!int.TryParse(Console.ReadLine(), out int k))
                {
                    Console.WriteLine("Ошибка ввода");
                    return;
                }

                try
                {
                    if (k < 6 || k > 14)
                        throw new Exception("Число должно быть от 6 до 14");

                    string cardName = k switch
                    {
                        6 => "Шестерка",
                        7 => "Семерка",
                        8 => "Восьмерка",
                        9 => "Девятка",
                        10 => "Десятка",
                        11 => "Валет",
                        12 => "Дама",
                        13 => "Король",
                        14 => "Туз",
                        _ => "Неизвестно"
                    };

                    Console.WriteLine($"Карта: {cardName}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
                finally
                {
                    Console.WriteLine("Проверка завершена");
                }
            }

            // ----------------------------
            // ЗАДАНИЕ 3
            // ----------------------------
            {
                Console.WriteLine("\n3)");
                Console.Write("Введите профессию: ");

                string input = Console.ReadLine().ToLower();
                string output = input switch
                {
                    "jabron!" => "Patron Tequila",
                    "school counselor" => "Anything with Alcohol",
                    "programmer" => "Hipster Craft Beer",
                    "bike gang member" => "Moonshine",
                    "politician" => "Your tax dollars",
                    "rapper" => "Cristal",
                    _ => "Beer"
                };

                Console.WriteLine($"Напиток: {output}");
            }

            // ----------------------------
            // ЗАДАНИЕ 4
            // ----------------------------
            {
                Console.WriteLine("\n4)");
                Console.Write("Введите номер дня (1-7): ");

                if (!int.TryParse(Console.ReadLine(), out int dayNumber))
                {
                    Console.WriteLine("Ошибка ввода");
                    return;
                }

                if (dayNumber >= 1 && dayNumber <= 7)
                {
                    DayOfWeek day = (DayOfWeek)dayNumber;
                    Console.WriteLine($"День недели: {day}");
                }
                else
                {
                    Console.WriteLine("Ошибка: число должно быть от 1 до 7");
                }
            }

            // ----------------------------
            // ЗАДАНИЕ 5
            // ----------------------------
            {
                Console.WriteLine("\n5)");

                string[] toys = { "Car", "Hello Kitty", "Ball", "Barbie doll", "Lego", "Hello Kitty", "Robot" };
                int dollCount = 0;

                foreach (string toy in toys)
                {
                    if (toy == "Hello Kitty" || toy == "Barbie doll")
                        dollCount++;
                }

                Console.WriteLine($"Кукол в сумке: {dollCount}");
            }
        }
    }
}