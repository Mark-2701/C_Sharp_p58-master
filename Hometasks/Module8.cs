using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace C_Sharp_P58.Hometasks
{
    public class Module8
    {
        private bool IsEven(int n) => n % 2 == 0;
        private bool IsOdd(int n) => n % 2 != 0;

        private bool IsPrime(int n)
        {
            if (n < 2) return false;
            for (int i = 2; i * i <= n; i++)
                if (n % i == 0) return false;
            return true;
        }

        private bool IsFibonacci(int n)
        {
            if (n < 0) return false;
            long x1 = 5L * n * n + 4;
            long x2 = 5L * n * n - 4;
            return IsPerfectSquare(x1) || IsPerfectSquare(x2);
        }

        private bool IsPerfectSquare(long x)
        {
            long s = (long)Math.Sqrt(x);
            return s * s == x;
        }

        public int[] Filter(int[] array, Predicate<int> predicate)
        {
            var result = new List<int>();
            foreach (var n in array)
                if (predicate(n)) result.Add(n);
            return result.ToArray();
        }

        public int[] GetEvens(int[] array) => Filter(array, IsEven);
        public int[] GetOdds(int[] array) => Filter(array, IsOdd);
        public int[] GetPrimes(int[] array) => Filter(array, IsPrime);
        public int[] GetFibonacci(int[] array) => Filter(array, IsFibonacci);

        public void ShowCurrentTime() =>
            Console.WriteLine("Поточний час: " + DateTime.Now.ToString("HH:mm:ss"));

        public void ShowCurrentDate() =>
            Console.WriteLine("Поточна дата: " + DateTime.Now.ToString("dd.MM.yyyy"));

        public void ShowCurrentDayOfWeek() =>
            Console.WriteLine("День тижня: " + DateTime.Now.DayOfWeek);

        public double TriangleArea(double a, double b, double c)
        {
            double p = (a + b + c) / 2.0;
            return Math.Sqrt(p * (p - a) * (p - b) * (p - c));
        }

        public double RectangleArea(double w, double h) => w * h;

        private const string Vowels = "aeiouAEIOUаеєиіїоуюяАЕЄИІЇОУЮЯ";

        public int CountVowels(string s) => s.Count(c => Vowels.Contains(c));
        public int CountConsonants(string s) => s.Count(c => char.IsLetter(c) && !Vowels.Contains(c));
        public int GetLength(string s) => s.Length;

        public void Run()
        {
            Console.WriteLine("ЗАВДАННЯ 1");
            int[] numbers = { 1, 2, 3, 4, 5, 8, 13, 21, 22, 34, 55, 100, 121 };
            Console.WriteLine("Масив: " + string.Join(", ", numbers));
            Console.WriteLine("Парні: " + string.Join(", ", GetEvens(numbers)));
            Console.WriteLine("Непарні: " + string.Join(", ", GetOdds(numbers)));
            Console.WriteLine("Прості: " + string.Join(", ", GetPrimes(numbers)));
            Console.WriteLine("Фібоначчі: " + string.Join(", ", GetFibonacci(numbers)));
            Console.WriteLine();

            Console.WriteLine("ЗАВДАННЯ 2");
            Action showTime = ShowCurrentTime;
            Action showDate = ShowCurrentDate;
            Action showDay = ShowCurrentDayOfWeek;
            showTime(); showDate(); showDay();

            Func<double, double, double, double> triArea = TriangleArea;
            Func<double, double, double> rectArea = RectangleArea;
            Console.WriteLine($"Площа трикутника (3,4,5) = {triArea(3, 4, 5):F2}");
            Console.WriteLine($"Площа прямокутника (4,5) = {rectArea(4, 5):F2}");

            Predicate<int> isPositive = n => n > 0;
            Console.WriteLine($"Чи 5 позитивне? {isPositive(5)}");
            Console.WriteLine();

            Console.WriteLine("ЗАВДАННЯ 4");
            string text = "Hello, World! Привіт, Світ!";
            Func<string, int> vowelCounter = CountVowels;
            Func<string, int> consonantCounter = CountConsonants;
            Func<string, int> lengthGetter = GetLength;

            Console.WriteLine($"Текст: \"{text}\"");
            Console.WriteLine($"Голосних: {vowelCounter(text)}");
            Console.WriteLine($"Приголосних: {consonantCounter(text)}");
            Console.WriteLine($"Довжина: {lengthGetter(text)}");
            Console.WriteLine();
        }
    }
}