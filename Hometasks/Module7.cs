using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace C_Sharp_P58.Hometasks
{
    internal class Module7
    {
        public void Run()
        {
            RunTask1();
            RunTask2();
            RunTask3();
            RunTask4();
            RunTask5();
        }
        private void RunTask1()
        {
            Console.WriteLine("Завдання 1");
            var arr = new Task1To3.Array(new[] { 1, 5, 8, 5, 2, 10, 5 });
            Console.WriteLine($"Менших за 5: {arr.Less(5)}");
            Console.WriteLine($"Більших за 5: {arr.Greater(5)}");
            Console.WriteLine();
        }

        private void RunTask2()
        {
            Console.WriteLine("Завдання 2");
            var arr = new Task1To3.Array(new[] { 1, 5, 8, 5, 2, 10, 5 });
            arr.ShowEven();
            arr.ShowOdd();
            Console.WriteLine();
        }

        private void RunTask3()
        {
            Console.WriteLine("Завдання 3");
            var arr = new Task1To3.Array(new[] { 1, 5, 8, 5, 2, 10, 5 });
            Console.WriteLine($"Унікальних значень: {arr.CountDistinct()}");
            Console.WriteLine($"Рівних 5: {arr.EqualToValue(5)}");
            Console.WriteLine();
        }

        private void RunTask4()
        {
            Console.WriteLine("Завдання 4");
            Task4.IRemoteControl[] devices =
            {
            new Task4.Tv("Samsung QLED"),
            new Task4.Radio("Sony FM")
        };

            foreach (var device in devices)
            {
                device.TurnOn();
                device.SetChannel(7);
                device.TurnOff();
            }
            Console.WriteLine();
        }

        private void RunTask5()
        {
            Console.WriteLine("Завдання 5");
            Task5.IValidator[] validators =
            {
            new Task5.PasswordValidator("Pass123!"),
            new Task5.PasswordValidator("123"),
            new Task5.EmailValidator("user@example.com"),
            new Task5.EmailValidator("invalid-email")
        };

            foreach (var validator in validators)
            {
                Console.WriteLine($"{validator.GetType().Name}: {validator.Validate()}");
            }
            Console.WriteLine();
        }
    }

    namespace Task1To3
    {
        public interface ICalc
        {
            int Less(int valueToCompare);
            int Greater(int valueToCompare);
        }

        public interface IOutput2
        {
            void ShowEven();
            void ShowOdd();
        }

        public interface ICalc2
        {
            int CountDistinct();
            int EqualToValue(int valueToCompare);
        }

        public class Array : ICalc, IOutput2, ICalc2
        {
            private readonly int[] _items;

            public Array(int[] items)
            {
                _items = items ?? throw new ArgumentNullException(nameof(items));
            }

            public int Less(int valueToCompare) =>
                _items.Count(x => x < valueToCompare);

            public int Greater(int valueToCompare) =>
                _items.Count(x => x > valueToCompare);

            public void ShowEven()
            {
                var even = _items.Where(x => x % 2 == 0);
                Console.WriteLine($"Парні: {string.Join(", ", even)}");
            }

            public void ShowOdd()
            {
                var odd = _items.Where(x => x % 2 != 0);
                Console.WriteLine($"Непарні: {string.Join(", ", odd)}");
            }

            public int CountDistinct() =>
                _items.Distinct().Count();

            public int EqualToValue(int valueToCompare) =>
                _items.Count(x => x == valueToCompare);
        }
    }

    namespace Task4
    {
        public interface IRemoteControl
        {
            void TurnOn();
            void TurnOff();
            void SetChannel(int channel);
        }

        public class Tv : IRemoteControl
        {
            public string Name { get; }
            private bool _isOn;
            private int _channel = 1;

            public Tv(string name) => Name = name;

            public void TurnOn()
            {
                _isOn = true;
                Console.WriteLine($"Телевізор {Name}: увімкнено.");
            }

            public void TurnOff()
            {
                _isOn = false;
                Console.WriteLine($"Телевізор {Name}: вимкнено.");
            }

            public void SetChannel(int channel)
            {
                if (!_isOn)
                {
                    Console.WriteLine($"Телевізор {Name}: неможливо змінити канал, пристрій вимкнено.");
                    return;
                }
                _channel = channel;
                Console.WriteLine($"Телевізор {Name}: канал змінено на {_channel}.");
            }
        }

        public class Radio : IRemoteControl
        {
            public string Name { get; }
            private bool _isOn;
            private int _channel = 88;

            public Radio(string name) => Name = name;

            public void TurnOn()
            {
                _isOn = true;
                Console.WriteLine($"Радіо {Name}: увімкнено.");
            }

            public void TurnOff()
            {
                _isOn = false;
                Console.WriteLine($"Радіо {Name}: вимкнено.");
            }

            public void SetChannel(int channel)
            {
                if (!_isOn)
                {
                    Console.WriteLine($"Радіо {Name}: неможливо змінити частоту/канал, пристрій вимкнено.");
                    return;
                }
                _channel = channel;
                Console.WriteLine($"Радіо {Name}: налаштовано на канал {_channel}.");
            }
        }
    }

    namespace Task5
    {
        public interface IValidator
        {
            bool Validate();
        }

        public class PasswordValidator : IValidator
        {
            public string Password { get; }

            public PasswordValidator(string password) => Password = password;

            public bool Validate()
            {
                if (string.IsNullOrWhiteSpace(Password) || Password.Length < 6)
                    return false;

                bool hasDigit = Password.Any(char.IsDigit);
                bool hasLetter = Password.Any(char.IsLetter);
                return hasDigit && hasLetter;
            }
        }

        public class EmailValidator : IValidator
        {
            public string Email { get; }

            public EmailValidator(string email) => Email = email;

            public bool Validate()
            {
                if (string.IsNullOrWhiteSpace(Email))
                    return false;

                return Regex.IsMatch(Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
            }
        }
    }
}

