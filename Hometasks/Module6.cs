using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.Hometasks
{
    internal class Module6
    {
        public void Run()
        {
            RunTask1();
            RunTask2();
            RunTask3();
            RunTask4();
            RunTask5();
            RunTask6();
        }

        private void RunTask1()
        {
            Console.WriteLine("Завдання 1");
            var laptop = new Task1.Product("Ноутбук", 27000, 50);
            laptop.Display();
            laptop.DecreasePrice(1200.75m);
            laptop.Display();
            Console.WriteLine();
        }

        private void RunTask2()
        {
            Console.WriteLine("Завдання 2");
            Task2.Device[] devices =
            {
            new Task2.Kettle("Bosch", "1.5 л, 2100 Вт"),
            new Task2.Microwave("LG chef", "20 л, інвертор"),
            new Task2.Car("Toyota Corolla", "2.0 гібрид, автомат"),
            new Task2.Steamboat("Titan", "Паровий двигун, круїзний")
        };

            foreach (var d in devices)
            {
                d.Show();
                d.Desc();
                d.Sound();
            }
            Console.WriteLine();
        }

        private void RunTask3()
        {
            Console.WriteLine("Завдання 3");
            Task3.MusicalInstrument[] instruments =
            {
            new Task3.Violin("Скрипка", "4 струни, корпус з ялини й клена"),
            new Task3.Trombone("Тромбон", "Мідний духовий з кулісою"),
            new Task3.Ukulele("Укулеле", "4 нейлонові струни, компактне"),
            new Task3.Cello("Віолончель", "Басовий смичковий інструмент")
        };

            foreach (var i in instruments)
            {
                i.Show();
                i.Desc();
                i.Sound();
                i.History();
            }
            Console.WriteLine();
        }

        private void RunTask4()
        {
            Console.WriteLine("Завдання 4");
            Task4.Worker[] workers =
            {
            new Task4.President("Олена Коваль"),
            new Task4.Security("Ігор Мельник"),
            new Task4.Manager("Марія Ткач"),
            new Task4.Engineer("Андрій Бондар")
        };

            foreach (var w in workers)
                w.Print();
            Console.WriteLine();
        }

        private void RunTask5()
        {
            Console.WriteLine("Завдання 5");
            var course = new Task5.Course("Основи C#", 40);
            var onlineCourse = new Task5.OnlineCourse("ASP.NET Core", 60, "Prometheus");
            Console.WriteLine(course);
            Console.WriteLine(onlineCourse);
            Console.WriteLine();
        }

        private void RunTask6()
        {
            Console.WriteLine("Завдання 6");
            var products = new List<Task6.Product>
        {
            new Task6.Electronics("Телевізор", 30000m),
            new Task6.Furniture("Диван", 14000m),
            new Task6.Furniture("Стілець", 2500m)
        };

            foreach (var p in products)
            {
                Console.WriteLine($"{p.Name}: ціна {p.Price} грн, знижка {p.CalculateDiscount()} грн");
            }
            Console.WriteLine();
        }
    }

   
    namespace Task1
    {
        public class Money
        {
            public string Currency { get; protected set; }
            public int WholePart { get; protected set; }
            public int Cents { get; protected set; }

            public Money(int wholePart, int cents, string currency = "грн")
            {
                Currency = currency;
                SetValues(wholePart, cents);
            }

            public void SetValues(int wholePart, int cents)
            {
                long totalCents = (long)wholePart * 100 + cents;
                if (totalCents < 0)
                    throw new ArgumentException("Сума не може бути від'ємною.");

                WholePart = (int)(totalCents / 100);
                Cents = (int)(totalCents % 100);
            }

            public void SetWholePart(int wholePart) => SetValues(wholePart, Cents);
            public void SetCents(int cents) => SetValues(WholePart, cents);

            public virtual void Display()
            {
                Console.WriteLine($"{WholePart},{Cents:D2} {Currency}");
            }
        }

        public class Product : Money
        {
            public string Name { get; set; }

            public Product(string name, int wholePart, int cents, string currency = "грн")
                : base(wholePart, cents, currency)
            {
                Name = name;
            }

            public void DecreasePrice(decimal amount)
            {
                if (amount < 0)
                    throw new ArgumentException("Знижка не може бути від'ємною.");

                long currentTotalCents = (long)WholePart * 100 + Cents;
                long discountCents = (long)Math.Round(amount * 100m, MidpointRounding.AwayFromZero);
                long newTotalCents = Math.Max(0, currentTotalCents - discountCents);

                WholePart = (int)(newTotalCents / 100);
                Cents = (int)(newTotalCents % 100);
            }

            public override void Display()
            {
                Console.WriteLine($"Товар: {Name} | Ціна: {WholePart},{Cents:D2} {Currency}");
            }
        }
    }

 
    namespace Task2
    {
        public abstract class Device
        {
            public string Name { get; protected set; }
            public string Characteristics { get; protected set; }

            protected Device(string name, string characteristics)
            {
                Name = name;
                Characteristics = characteristics;
            }

            public abstract void Sound();

            public virtual void Show()
            {
                Console.WriteLine($"Пристрій: {Name}");
            }

            public virtual void Desc()
            {
                Console.WriteLine($"Опис ({Name}): {Characteristics}");
            }
        }

        public class Kettle : Device
        {
            public Kettle(string name, string characteristics) : base(name, characteristics) { }
            public override void Sound() => Console.WriteLine($"{Name}: Ш-ш-ш... закипає вода.");
        }

        public class Microwave : Device
        {
            public Microwave(string name, string characteristics) : base(name, characteristics) { }
            public override void Sound() => Console.WriteLine($"{Name}: М-м-м... Дінь!");
        }

        public class Car : Device
        {
            public Car(string name, string characteristics) : base(name, characteristics) { }
            public override void Sound() => Console.WriteLine($"{Name}: Врум-врум!");
        }

        public class Steamboat : Device
        {
            public Steamboat(string name, string characteristics) : base(name, characteristics) { }
            public override void Sound() => Console.WriteLine($"{Name}: Ту-тууу!");
        }
    }

   
    namespace Task3
    {
        public abstract class MusicalInstrument
        {
            public string Name { get; protected set; }
            public string Characteristics { get; protected set; }

            protected MusicalInstrument(string name, string characteristics)
            {
                Name = name;
                Characteristics = characteristics;
            }

            public abstract void Sound();
            public abstract void History();

            public virtual void Show()
            {
                Console.WriteLine($"Інструмент: {Name}");
            }

            public virtual void Desc()
            {
                Console.WriteLine($"Опис ({Name}): {Characteristics}");
            }
        }

        public class Violin : MusicalInstrument
        {
            public Violin(string name, string characteristics) : base(name, characteristics) { }
            public override void Sound() => Console.WriteLine($"{Name}: Мелодійне смичкове звучання.");
            public override void History() => Console.WriteLine($"{Name}: Сформувалася в Італії на початку XVI століття.");
        }

        public class Trombone : MusicalInstrument
        {
            public Trombone(string name, string characteristics) : base(name, characteristics) { }
            public override void Sound() => Console.WriteLine($"{Name}: Низький мідний гул.");
            public override void History() => Console.WriteLine($"{Name}: Виник у XV столітті як еволюція середньовічної сакбути.");
        }

        public class Ukulele : MusicalInstrument
        {
            public Ukulele(string name, string characteristics) : base(name, characteristics) { }
            public override void Sound() => Console.WriteLine($"{Name}: Дзвінкий перебір струн.");
            public override void History() => Console.WriteLine($"{Name}: З'явилося на Гаваях у XIX столітті на основі португальських інструментів.");
        }

        public class Cello : MusicalInstrument
        {
            public Cello(string name, string characteristics) : base(name, characteristics) { }
            public override void Sound() => Console.WriteLine($"{Name}: Глибокий оксамитовий тембр.");
            public override void History() => Console.WriteLine($"{Name}: Оформилася у XVI–XVII століттях у Північній Італії.");
        }
    }

   
    namespace Task4
    {
        public abstract class Worker
        {
            public string FullName { get; set; }

            protected Worker(string fullName)
            {
                FullName = fullName;
            }

            public abstract void Print();
        }

        public class President : Worker
        {
            public President(string fullName) : base(fullName) { }
            public override void Print() => Console.WriteLine($"Президент: {FullName} — стратегічне управління компанією.");
        }

        public class Security : Worker
        {
            public Security(string fullName) : base(fullName) { }
            public override void Print() => Console.WriteLine($"Охоронник: {FullName} — контроль доступу та безпека об'єкта.");
        }

        public class Manager : Worker
        {
            public Manager(string fullName) : base(fullName) { }
            public override void Print() => Console.WriteLine($"Менеджер: {FullName} — координація процесів, клієнтів і команди.");
        }

        public class Engineer : Worker
        {
            public Engineer(string fullName) : base(fullName) { }
            public override void Print() => Console.WriteLine($"Інженер: {FullName} — проєктування, розробка та технічна підтримка.");
        }
    }

 
    namespace Task5
    {
        public class Course
        {
            public string Name { get; set; }
            public int Duration { get; set; }

            public Course(string name, int duration)
            {
                Name = name;
                Duration = duration;
            }

            public override string ToString()
            {
                return $"Курс: {Name}, тривалість: {Duration} год.";
            }
        }

        public class OnlineCourse : Course
        {
            public string Platform { get; set; }

            public OnlineCourse(string name, int duration, string platform)
                : base(name, duration)
            {
                Platform = platform;
            }

            public override string ToString()
            {
                return $"{base.ToString()} Платформа: {Platform}";
            }
        }
    }

   
    namespace Task6
    {
        public abstract class Product
        {
            public string Name { get; set; }
            public decimal Price { get; set; }

            protected Product(string name, decimal price)
            {
                Name = name;
                Price = price;
            }

            public abstract decimal CalculateDiscount();
        }

        public class Electronics : Product
        {
            public Electronics(string name, decimal price) : base(name, price) { }

            public override decimal CalculateDiscount()
            {
                return Math.Min(Price * 0.10m, 2000m);
            }
        }

        public class Furniture : Product
        {
            public Furniture(string name, decimal price) : base(name, price) { }

            public override decimal CalculateDiscount()
            {
                decimal rate = Price >= 10000m ? 0.15m : 0.05m;
                return Price * rate;
            }
        }
    }
}
