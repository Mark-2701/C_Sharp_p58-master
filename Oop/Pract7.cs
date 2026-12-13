using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.Oop
{
    internal class Pract7
    {
        public void Run()
        {
            Array arr = new() { Data = [6, 1, 2, 0, 3, 4, 5] };
            String addon;
            if (arr is IMath math)
            {
                addon = $" min: {math.Min()}, max: {math.Max()}, avg: {math.Avg():F2},includes 3: {math.Search(3)}, includes 7: {math.Search(7)} "; 
            }
            else addon = " -- END OF MESSAGE --";

            if(arr is IOtput otp)
            {
                otp.Show();
                Console.WriteLine();
                otp.Show(addon);
                Console.WriteLine();
            }
            else
            {
                Console.WriteLine("Object does not implement IOtput");
            }

            if(arr is ISort srt)
            {
                bool? sortDirection = AskSortDirection();

                if (sortDirection.HasValue)
                {
                    srt.SortByParam(sortDirection.Value);
                    string label = sortDirection.Value ? " -- ASC --" : " -- DESC --";
                    arr.Show(label);
                    Console.WriteLine();
                }
                else
                {
                    Console.WriteLine("Сортування пропущено.");
                }
            }
        }

        private static bool? AskSortDirection()
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("Оберіть напрямок сортування масиву:");
                Console.WriteLine("1 - За зростанням (ASC)");
                Console.WriteLine("2 - За спаданням (DESC)");
                Console.WriteLine("0 - Не сортувати");
                Console.Write("Ваш вибір: ");

                string? input = Console.ReadLine()?.Trim();

                switch (input)
                {
                    case "1":
                        return true;
                    case "2":
                        return false;
                    case "0":
                        return null;
                    default:
                        Console.WriteLine("Некоректний вибір. Введіть 1, 2 або 0.");
                        break;
                }
            }
        }
    }


    interface IOtput
    {
        void Show();
        void Show(String addon);
    }
    interface IMath
    {
        int Max();
        int Min();
        float Avg();
        bool Search(int valueToSearch);
    }
    interface ISort
    {
        void SortAsc();
        void SortDesc();
        void SortByParam(bool isAsc);
    }
    class Array : IOtput, IMath, ISort
    {
        public int[] Data { get; set; } = [];

        public float Avg()
        {
            return (float)Data.Average();
        }

        public int Max()
        {
            return Data.Max();
        }

        public int Min()
        {
            return Data.Min();
        }

        public bool Search(int valueToSearch)
        {
            return Data.Any(x => x == valueToSearch);
        }

        public void Show()
        {
            Console.Write(String.Join(", ", Data));
        }

        public void Show(string addon)
        {
            Show();
            Console.Write(addon);
        }

        public void SortAsc()
        {
            Data.Sort();
        }

        public void SortByParam(bool isAsc)
        {
            if (isAsc) SortAsc(); else SortDesc();
        }

        public void SortDesc()
        {
            Data.Sort((a,b) => b.CompareTo(a));
        }
    }
}
