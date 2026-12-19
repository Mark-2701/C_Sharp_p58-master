using System;
using System.Collections.Generic;
using System.Numerics;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace C_Sharp_P58.Generics
{
    internal class Intro
    {
        public void Run()
        {
            Console.WriteLine("Generic - узагальнене програмування");
            Type dbl = typeof(double);
            Console.WriteLine(FirstG<int>(10, 20));
            Console.WriteLine(MaxG<int>(2, 12));
            Console.WriteLine(MaxG<string>("2", "12"));
            Console.WriteLine(Max<int>(1, 2, 3, 4));
            Console.WriteLine(Max<int>(2, 3, 4));
            Console.WriteLine(Max<int>([2, 3, 4]));

            Console.WriteLine(Sum<int>(1, 2, 3, 4, 5));
            Console.WriteLine(Sum<string>("1", "2", "3", "4", "5"));
            Console.WriteLine("------------------------------------");
            Queue<int> queue = new();
            Console.WriteLine("QUEUE");
            queue.Enqueue(10);
            queue.Enqueue(20);
            queue.Enqueue(30);
            try { while (true) Console.WriteLine(queue.Dequeue()); }
            catch { Console.WriteLine("--- END ---"); }
        }

        // узагальнена функція, що повертає перший аргумент
        public T FirstG<T>(T x, T y) => x;

        // якщо над типами передбачаються операції, то необхідно
        // додати обмеження щодо припустимих типів
        // 
        //       вимагаємо, щоб Т імплементовував інтерфейс порівняння    
        //                           |
        public T MaxG<T>(T x, T y) where T : IComparable<T> =>
            x.CompareTo(y) > 0 ? x : y;

        // Варіадичні функції/методи або "варіадіки" (variadic) -
        // такі, що можуть приймати довільну кількість аргументів
        // одного типу. Оголошуються з оператором "params"
        public T Max<T>(params T[] args) where T : IComparable<T>
        {
            T max = args[0];
            foreach (T x in args)
            {
                if (x.CompareTo(max) > 0)
                {
                    max = x;
                }
            }
            return max;
        }

        public T Sum<T>(params T[] args)
        {
            dynamic s = (dynamic)args[0]!;
            foreach (T x in args.Skip(1))
            {
                s += (dynamic)x!;
            }
            return s;
        }

    }

}
/* Generic - узагальнене програмування
 * Можна розглядати як розвиток шаблонного (template) програмування у С++
 * Проте
 * - template швидше є "заготовкою" за якою компілятор створює копії
 *    під кожен знайдений тип даних
 * - Generic дозволяє прямо передавати тип даних без необхідності 
 *    створення копій
 * Узагальнене програмування - створення коду, який придатний для роботи
 * з різними типами даних, які передаються в якості додаткового параметра.
 */