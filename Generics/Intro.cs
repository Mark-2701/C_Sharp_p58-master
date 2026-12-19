using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.Generics
{
    internal class Intro
    {
        public void Run()
        {
            Console.WriteLine("Generic - generalized programming");
            Type dlb = typeof(double);
            Console.WriteLine( FirstG<int>(10, 20) );
        }

        public T FirstG<T>(T x, T y) => x;

        //public T MaxG<T>(T x, T y) => x > y ? x : y;
    }
}
