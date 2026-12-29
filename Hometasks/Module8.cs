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

        public class CreditCard
        {
            public string CardNumber { get; }
            public string OwnerName { get; }
            public DateTime ExpiryDate { get; }
            private int _pin;
            public decimal CreditLimit { get; set; }
            public decimal Balance { get; private set; }
            public decimal TargetAmount { get; set; }

            public event Action<decimal>? OnDeposit;
            public event Action<decimal>? OnWithdraw;
            public event Action? OnCreditStarted;
            public event Action<decimal>? OnTargetReached;
            public event Action? OnPinChanged;

            private bool _creditInUse;

            public CreditCard(string cardNumber, string ownerName, DateTime expiryDate,
                              int pin, decimal creditLimit, decimal balance = 0)
            {
                CardNumber = cardNumber;
                OwnerName = ownerName;
                ExpiryDate = expiryDate;
                _pin = pin;
                CreditLimit = creditLimit;
                Balance = balance;
            }

            public bool VerifyPin(int pin) => _pin == pin;

            public void Deposit(decimal amount, int pin)
            {
                if (!VerifyPin(pin)) { Console.WriteLine("Невірний PIN."); return; }
                if (amount <= 0) { Console.WriteLine("Сума має бути > 0."); return; }

                Balance += amount;
                OnDeposit?.Invoke(amount);

                if (_creditInUse && Balance >= 0)
                {
                    _creditInUse = false;
                    Console.WriteLine("Кредит погашено.");
                }

                if (TargetAmount > 0 && Balance >= TargetAmount)
                    OnTargetReached?.Invoke(Balance);
            }

            public bool Withdraw(decimal amount, int pin)
            {
                if (!VerifyPin(pin)) { Console.WriteLine("Невірний PIN."); return false; }
                if (amount <= 0) { Console.WriteLine("Сума має бути > 0."); return false; }

                decimal available = Balance + CreditLimit;
                if (amount > available)
                {
                    Console.WriteLine("Недостатньо коштів.");
                    return false;
                }

                bool willUseCredit = amount > Balance;
                Balance -= amount;
                OnWithdraw?.Invoke(amount);

                if (willUseCredit && !_creditInUse)
                {
                    _creditInUse = true;
                    OnCreditStarted?.Invoke();
                }

                return true;
            }

            public bool ChangePin(int oldPin, int newPin)
            {
                if (!VerifyPin(oldPin)) { Console.WriteLine("Невірний старий PIN."); return false; }
                if (newPin < 1000 || newPin > 9999) { Console.WriteLine("PIN 4-значний."); return false; }
                _pin = newPin;
                OnPinChanged?.Invoke();
                return true;
            }

            public override string ToString() =>
                $"Картка {CardNumber} ({OwnerName}), до {ExpiryDate:MM/yyyy}, " +
                $"баланс: {Balance:F2}, ліміт: {CreditLimit:F2}";
        }

        private const string Vowels = "aeiouAEIOUаеєиіїоуюяАЕЄИІЇОУЮЯ";

        public int CountVowels(string s) => s.Count(c => Vowels.Contains(c));
        public int CountConsonants(string s) => s.Count(c => char.IsLetter(c) && !Vowels.Contains(c));
        public int GetLength(string s) => s.Length;

        public void PrintToScreen(string message) =>
            Console.WriteLine("[ЕКРАН] " + message);

        public void WriteToFile(string message)
        {
            string path = "log.txt";
            File.AppendAllText(path, $"[{DateTime.Now:HH:mm:ss}] {message}{Environment.NewLine}");
            Console.WriteLine("[ФАЙЛ] Записано у " + path);
        }

        public bool CheckPositive(int n)
        {
            Console.WriteLine($"  Перевірка 'позитивне' для {n}: {(n > 0 ? "OK" : "FAIL")}");
            return n > 0;
        }

        public bool CheckEven(int n)
        {
            Console.WriteLine($"  Перевірка 'парне' для {n}: {(n % 2 == 0 ? "OK" : "FAIL")}");
            return n % 2 == 0;
        }

        public bool CheckLessThan100(int n)
        {
            Console.WriteLine($"  Перевірка '< 100' для {n}: {(n < 100 ? "OK" : "FAIL")}");
            return n < 100;
        }

        public Func<int, bool> BuildChain(params Func<int, bool>[] checks)
        {
            return n =>
            {
                foreach (var check in checks)
                    if (!check(n)) return false;
                return true;
            };
        }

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

            Console.WriteLine("ЗАВДАННЯ 3");
            var card = new CreditCard("1234-5678-9012-3456", "Іваненко І.І.",
                                      DateTime.Now.AddYears(3), 1234, 5000m, 1000m);
            card.TargetAmount = 1500m;

            card.OnDeposit += amt => Console.WriteLine($"[ПОДІЯ] Поповнення на {amt:F2}");
            card.OnWithdraw += amt => Console.WriteLine($"[ПОДІЯ] Витрата {amt:F2}");
            card.OnCreditStarted += () => Console.WriteLine("[ПОДІЯ] Почато використання кредиту!");
            card.OnTargetReached += bal => Console.WriteLine($"[ПОДІЯ] Досягнуто цільової суми! Баланс: {bal:F2}");
            card.OnPinChanged += () => Console.WriteLine("[ПОДІЯ] PIN змінено.");

            Console.WriteLine(card);
            card.Deposit(400m, 1234);
            card.Deposit(200m, 1234);
            card.Withdraw(2000m, 1234);
            card.ChangePin(1234, 5678);
            Console.WriteLine(card);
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

            Console.WriteLine("ЗАВДАННЯ 5");
            Action<string> multi = PrintToScreen;
            multi += WriteToFile;
            multi("Тестове повідомлення через багатоадресатний делегат");
            multi("Ще одне повідомлення");
            Console.WriteLine();

            Console.WriteLine("ЗАВДАННЯ 6");
            var chain = BuildChain(CheckPositive, CheckEven, CheckLessThan100);
            int[] testValues = { 4, 101, -2, 50, 7 };
            foreach (var v in testValues)
            {
                Console.WriteLine($"Число {v}:");
                bool ok = chain(v);
                Console.WriteLine($"  Результат: {(ok ? "ПРОЙШЛО" : "НЕ ПРОЙШЛО")}\n");
            }
        }
    }
}

