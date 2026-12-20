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
            MessagePrinter[] printers = [PrintLower, PrintUpper];
            String message = "Hello, World!";
            Console.WriteLine($"regestrated printers: {printers.Length}");
            Console.WriteLine("Which to use");
            int choice = Convert.ToInt32(Console.Read() - '0');
            printers[choice - 1](message);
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
