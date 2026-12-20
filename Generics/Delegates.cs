using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;

namespace C_Sharp_P58.Generics
{
    internal class Delegates
    {
        delegate void EmptyMethod();
        public void Run()
        {
            Console.WriteLine("Delegates");
            Execute(PrintHello);
            Execute(() => Console.WriteLine("Anonymous method"));
            Console.WriteLine("---------------------------------");
            var (bestIndex, res) = BestStrategy([1, 2, 3, 4, 5], [MeanArithmetic, MeanHarmonic]);
            Console.WriteLine($"Index of best strategy - {bestIndex} з рез-том {res}");
        }

        private void PrintHello()
        {
            Console.WriteLine("Hello");
        }

        private void Execute(params EmptyMethod[] actions)
        {
            foreach (var action in actions)
            {
                action();
            }
        }

        delegate double Strategy(int[] data);
        private (int, double) BestStrategy(int[] data, params Strategy[] strategies)
        {
            int n = 0;
            double res = strategies[0](data);
            for (int i = 1; i < strategies.Length; i++)
            {
                double r = strategies[i](data);
                if (r > res)
                {
                    res = r;
                    n = i;
                }
            }
            return (n, res);
        }
        private double MeanArithmetic(int[] data) => data.Sum() / data.Length;
        private double MeanHarmonic(int[] data) => data.Length / data.Select(x => 1.0 / x).Sum();
    }   
}