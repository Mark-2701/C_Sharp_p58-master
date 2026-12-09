using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.Types
{
    internal class Structures
    {
        public void Run()
        {
            Console.WriteLine("Структури");

            PointS a = new() { X = 10, Y = 20 };
            PointS b = a;          // оскільки це структури, робиться копія 
            Console.Write(a);      // a, b - дві різні структури
            Console.WriteLine(b);  // (10;20)(10;20)
            a.X = 30;              // зміни в а не зачипають b
            Console.Write(a);      // ! зміни стосуються лише а
            Console.WriteLine(b);  // (30;20)(10;20)
            b.Y = 40;
            Console.Write(a);
            Console.WriteLine(b);  // (30;20)(10;40)
            Console.WriteLine("*********************");
            PointC a2 = new() { X = 10, Y = 20 };
            PointC b2 = a2;         // оскільки це класи, робиться посилання
            Console.Write(a2);      // a, b - два різні посилання на реально один об'єкт
            Console.WriteLine(b2);  // (10;20)(10;20) 
            a2.X = 30;              // зміни в а - те ж саме, що зміни в b
            Console.Write(a2);      // ! зміни видно як в а, так і в b
            Console.WriteLine(b2);  // (30;20)(30;20)
            b2.Y = 40;
            Console.Write(a2);
            Console.WriteLine(b2);  // (30;40)(30;40)
        }
    }

    internal struct PointS
    {
        public double X { get; set; }
        public double Y { get; set; }
        public override string ToString()
        {
            return $"({X};{Y})";
        }
    }
    internal class PointC
    {
        public double X { get; set; }
        public double Y { get; set; }
        public override string ToString()
        {
            return $"({X};{Y})";
        }
    }
}
/* Структури - це базові типи для Value-об'єктів.
 * Об'єкти структур створюються у стеку (аналогічно локальним змінним)
 * Об'єкти класів - у "купі", у стеку зберігається лише посилання на них
 * Вираз new() для структур запускає їх конструктор в існуючому об'єкті
 * Вираз new() для класів запускає створення нового об'єкту
 * 
 * Складність виникає, коли структура є частиною класу
 internal class PointC
 { PointS p; }
 * Вирішується на рівні платформи шляхом упаковки/розпаковки (boxing/unboxing)
 *  при цьому створюється проміжний об'єкт з структурою, який поводиться як
 *  референсний тип, але за потреби роботи з ним, вилучається структура зі 
 *  своєю поведінкою.
 * Порада: краще запобігати роботі зі структурами в референсному контексті
 *  з метою покращення продуктивності.
 *  
 * Інший спосіб перевести структури до референсних типів - Nullable або ?
 * PointS - структура
 * PointS?  - референсний тип (box), який дозволяє значення null
 * Nullable<PointS>
 */