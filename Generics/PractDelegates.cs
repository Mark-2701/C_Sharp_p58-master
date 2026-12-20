using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.Generics
{
    internal class PractDelegates
    {
        delegate void MessagePrinter(String message);

        public void Run()
        {

        }

        private void PrintUpper(String message)
        {
            Console.WriteLine(message.ToUpper());
        }

        private void PrintLower(String message)
        {
            Console.WriteLine(message.ToLower());
        }
    }
}
