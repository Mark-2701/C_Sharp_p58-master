using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.Oop
{
    internal class Interfaces
    {
        public void Run()
        {
            IPublication[] publications = [
                new Post(){ Content="Hello" },
                new Message(){ Text="Hi" },
                new Post(){ Content="privet" },
                new Message(){ Text="pryvit" },
                ];
            foreach (var publication in publications)
            {
                if(publication is IPrintable prn)
                {
                    prn.Print();
                }
            }
        }

    }

    interface IPrintable
    {
        void Print();
    }

    interface IPublication { }

    class Message : IPrintable, IPublication
    {
        public String Text { get; set; } = "";
        public void Print()
        {
            Console.WriteLine(Text);
        }
    }

    class Post : IPublication
    {
        public String Content { get; set; } = "";
    }
}
