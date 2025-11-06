using System;

namespace lab3alg
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Задача 3.28: Работа с четырехзначным числом ===");
            Console.Write("Введите четырехзначное число: ");
            string input = Console.ReadLine();

            if (input.Length != 4 || !int.TryParse(input, out int number))
            {
                Console.WriteLine("Ошибка: Введите ровно четырехзначное число!");
                return;
            }

            Console.WriteLine();
            Console.WriteLine($"Исходное число: {number}");
            Console.WriteLine();

            // --- Способ 1: С выделением отдельных цифр ---
            Console.WriteLine("--- Способ 1: С выделением отдельных цифр ---");

            int thousands = number / 1000;       
            int hundreds = number / 100 % 10;   
            int tens = number / 10 % 10;        
            int units = number % 10;              

            Console.WriteLine($"Цифры: {thousands}, {hundreds}, {tens}, {units}");

            // а) Число справа налево
            int reversed = units * 1000 + tens * 100 + hundreds * 10 + thousands;
            Console.WriteLine($"а) Справа налево: {reversed}");

            // б) Переставить вторую и третью цифру
            int swapSecondThird = thousands * 1000 + tens * 100 + hundreds * 10 + units;
            Console.WriteLine($"б) Перестановка 2-й и 3-й цифр: {swapSecondThird}");

            // в) Переставить первую и третью цифру
            int swapFirstThird = tens * 1000 + hundreds * 100 + thousands * 10 + units;
            Console.WriteLine($"в) Перестановка 1-й и 3-й цифр: {swapFirstThird}");

            // г) Переставить две первые и две последние цифры
            int swapFirstTwoLastTwo = tens * 1000 + units * 100 + thousands * 10 + hundreds;
            Console.WriteLine($"г) Перестановка 2 первых и 2 последних: {swapFirstTwoLastTwo}");

            Console.WriteLine();

            // --- Способ 2: Без выделения отдельных цифр (через строки) ---
            Console.WriteLine("--- Способ 2: Без выделения отдельных цифр ---");

            // а) Справа налево
            string reversedStr = new string(input.Reverse().ToArray());
            int reversedAlt = int.Parse(reversedStr);
            Console.WriteLine($"а) Справа налево: {reversedAlt}");

            // б) Переставить вторую и третью цифру
            char[] charsB = input.ToCharArray();
            (charsB[1], charsB[2]) = (charsB[2], charsB[1]); 
            int swapSecondThirdAlt = int.Parse(new string(charsB));
            Console.WriteLine($"б) Перестановка 2-й и 3-й цифр: {swapSecondThirdAlt}");

            // в) Переставить первую и третью цифру
            char[] charsC = input.ToCharArray();
            (charsC[0], charsC[2]) = (charsC[2], charsC[0]);
            int swapFirstThirdAlt = int.Parse(new string(charsC));
            Console.WriteLine($"в) Перестановка 1-й и 3-й цифр: {swapFirstThirdAlt}");

            // г) Переставить две первые и две последние цифры
            char[] charsD = input.ToCharArray();
            (charsD[0], charsD[2]) = (charsD[2], charsD[0]);
            (charsD[1], charsD[3]) = (charsD[3], charsD[1]);
            int swapFirstTwoLastTwoAlt = int.Parse(new string(charsD));
            Console.WriteLine($"г) Перестановка 2 первых и 2 последних: {swapFirstTwoLastTwoAlt}");

            Console.WriteLine();
            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}