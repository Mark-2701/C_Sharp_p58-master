using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace C_Sharp_P58.Hometasks
{
    class Module9
    {
        public static void Swap<T>(ref T a, ref T b)
        {
            T temp = a;
            a = b;
            b = temp;
        }
        public class PriorityQueue<T>
        {
            private readonly List<(T Item, int Priority)> _items = new();

            public int Count => _items.Count;
            public bool IsEmpty => _items.Count == 0;

            public void Enqueue(T item, int priority)
            {
                _items.Add((item, priority));
                _items.Sort((x, y) => y.Priority.CompareTo(x.Priority));
            }

            public T Dequeue()
            {
                if (IsEmpty) throw new InvalidOperationException("Черга порожня.");
                var top = _items[0];
                _items.RemoveAt(0);
                return top.Item;
            }

            public T Peek()
            {
                if (IsEmpty) throw new InvalidOperationException("Черга порожня.");
                return _items[0].Item;
            }

            public void Clear() => _items.Clear();

            public bool Contains(T item) =>
                _items.Any(x => EqualityComparer<T>.Default.Equals(x.Item, item));

            public override string ToString() =>
                string.Join(", ", _items.Select(x => $"{x.Item}({x.Priority})"));
        }
        public class RingQueue<T>
        {
            private T[] _buffer;
            private int _head;
            private int _tail;
            private int _count;

            public RingQueue(int capacity = 8)
            {
                if (capacity <= 0) throw new ArgumentException("Місткість має бути > 0.");
                _buffer = new T[capacity];
            }

            public int Count => _count;
            public int Capacity => _buffer.Length;
            public bool IsEmpty => _count == 0;
            public bool IsFull => _count == _buffer.Length;

            public void Enqueue(T item)
            {
                if (IsFull) Resize(_buffer.Length * 2);
                _buffer[_tail] = item;
                _tail = (_tail + 1) % _buffer.Length;
                _count++;
            }

            public T Dequeue()
            {
                if (IsEmpty) throw new InvalidOperationException("Черга порожня.");
                T item = _buffer[_head];
                _buffer[_head] = default!;
                _head = (_head + 1) % _buffer.Length;
                _count--;
                return item;
            }

            public T Peek()
            {
                if (IsEmpty) throw new InvalidOperationException("Черга порожня.");
                return _buffer[_head];
            }

            public void Clear()
            {
                Array.Clear(_buffer, 0, _buffer.Length);
                _head = _tail = _count = 0;
            }

            private void Resize(int newCapacity)
            {
                T[] newBuffer = new T[newCapacity];
                for (int i = 0; i < _count; i++)
                    newBuffer[i] = _buffer[(_head + i) % _buffer.Length];
                _buffer = newBuffer;
                _head = 0;
                _tail = _count;
            }
        }
        public class SinglyLinkedList<T>
        {
            private class Node
            {
                public T Value;
                public Node? Next;
                public Node(T value) { Value = value; }
            }

            private Node? _head;
            private Node? _tail;

            public int Count { get; private set; }
            public bool IsEmpty => Count == 0;
            public T First => _head != null ? _head.Value : throw new InvalidOperationException("Список порожній.");
            public T Last => _tail != null ? _tail.Value : throw new InvalidOperationException("Список порожній.");

            public void AddFirst(T item)
            {
                var node = new Node(item) { Next = _head };
                _head = node;
                _tail ??= node;
                Count++;
            }

            public void AddLast(T item)
            {
                var node = new Node(item);
                if (_tail == null) { _head = _tail = node; }
                else { _tail.Next = node; _tail = node; }
                Count++;
            }

            public T RemoveFirst()
            {
                if (_head == null) throw new InvalidOperationException("Список порожній.");
                T value = _head.Value;
                _head = _head.Next;
                if (_head == null) _tail = null;
                Count--;
                return value;
            }

            public T RemoveLast()
            {
                if (_head == null) throw new InvalidOperationException("Список порожній.");
                if (_head == _tail)
                {
                    T v = _head.Value;
                    _head = _tail = null;
                    Count--;
                    return v;
                }
                var current = _head;
                while (current!.Next != _tail) current = current.Next;
                T value = _tail!.Value;
                _tail = current;
                _tail.Next = null;
                Count--;
                return value;
            }

            public bool Remove(T item)
            {
                if (_head == null) return false;
                if (EqualityComparer<T>.Default.Equals(_head.Value, item)) { RemoveFirst(); return true; }
                var prev = _head;
                while (prev.Next != null)
                {
                    if (EqualityComparer<T>.Default.Equals(prev.Next.Value, item))
                    {
                        if (prev.Next == _tail) _tail = prev;
                        prev.Next = prev.Next.Next;
                        Count--;
                        return true;
                    }
                    prev = prev.Next;
                }
                return false;
            }

            public bool Contains(T item)
            {
                var cur = _head;
                while (cur != null)
                {
                    if (EqualityComparer<T>.Default.Equals(cur.Value, item)) return true;
                    cur = cur.Next;
                }
                return false;
            }

            public void Clear() { _head = _tail = null; Count = 0; }

            public IEnumerable<T> AsEnumerable()
            {
                var cur = _head;
                while (cur != null) { yield return cur.Value; cur = cur.Next; }
            }
        }
        public class DoublyLinkedList<T>
        {
            private class Node
            {
                public T Value;
                public Node? Prev;
                public Node? Next;
                public Node(T value) { Value = value; }
            }

            private Node? _head;
            private Node? _tail;

            public int Count { get; private set; }
            public bool IsEmpty => Count == 0;
            public T First => _head != null ? _head.Value : throw new InvalidOperationException("Список порожній.");
            public T Last => _tail != null ? _tail.Value : throw new InvalidOperationException("Список порожній.");

            public void AddFirst(T item)
            {
                var node = new Node(item) { Next = _head };
                if (_head != null) _head.Prev = node;
                else _tail = node;
                _head = node;
                Count++;
            }

            public void AddLast(T item)
            {
                var node = new Node(item) { Prev = _tail };
                if (_tail != null) _tail.Next = node;
                else _head = node;
                _tail = node;
                Count++;
            }

            public T RemoveFirst()
            {
                if (_head == null) throw new InvalidOperationException("Список порожній.");
                T value = _head.Value;
                _head = _head.Next;
                if (_head != null) _head.Prev = null;
                else _tail = null;
                Count--;
                return value;
            }

            public T RemoveLast()
            {
                if (_tail == null) throw new InvalidOperationException("Список порожній.");
                T value = _tail.Value;
                _tail = _tail.Prev;
                if (_tail != null) _tail.Next = null;
                else _head = null;
                Count--;
                return value;
            }

            public bool Remove(T item)
            {
                var cur = _head;
                while (cur != null)
                {
                    if (EqualityComparer<T>.Default.Equals(cur.Value, item))
                    {
                        if (cur.Prev != null) cur.Prev.Next = cur.Next;
                        else _head = cur.Next;

                        if (cur.Next != null) cur.Next.Prev = cur.Prev;
                        else _tail = cur.Prev;

                        Count--;
                        return true;
                    }
                    cur = cur.Next;
                }
                return false;
            }

            public bool Contains(T item)
            {
                var cur = _head;
                while (cur != null)
                {
                    if (EqualityComparer<T>.Default.Equals(cur.Value, item)) return true;
                    cur = cur.Next;
                }
                return false;
            }

            public void Clear() { _head = _tail = null; Count = 0; }

            public IEnumerable<T> AsEnumerable()
            {
                var cur = _head;
                while (cur != null) { yield return cur.Value; cur = cur.Next; }
            }

            public IEnumerable<T> AsEnumerableReverse()
            {
                var cur = _tail;
                while (cur != null) { yield return cur.Value; cur = cur.Prev; }
            }
        }
        public static double FindMedianNumeric(IEnumerable<double> values)
        {
            var list = values.ToList();
            if (list.Count == 0) throw new ArgumentException("Колекція порожня.");

            list.Sort();
            int n = list.Count;
            if (n % 2 == 1) return list[n / 2];
            return (list[n / 2 - 1] + list[n / 2]) / 2.0;
        }
        public static T FindMedian<T>(IEnumerable<T> collection) where T : IComparable<T>
        {
            var list = collection.ToList();
            if (list.Count == 0) throw new ArgumentException("Колекція порожня.");

            list.Sort();
            int n = list.Count;
            if (n % 2 == 1) return list[n / 2];

            if (typeof(T) == typeof(int))
                return (T)(object)(((int)(object)list[n / 2 - 1] + (int)(object)list[n / 2]) / 2);
            if (typeof(T) == typeof(double))
                return (T)(object)(((double)(object)list[n / 2 - 1] + (double)(object)list[n / 2]) / 2.0);
            if (typeof(T) == typeof(long))
                return (T)(object)(((long)(object)list[n / 2 - 1] + (long)(object)list[n / 2]) / 2);

            return list[n / 2 - 1];
        }
        public void Run()
        {
            Console.WriteLine("=== Завдання 1. Swap ===");
            int a = 1, b = 2;
            Swap(ref a, ref b);
            Console.WriteLine($"Swap int: a={a}, b={b}");
            string s1 = "hello", s2 = "world";
            Swap(ref s1, ref s2);
            Console.WriteLine($"Swap string: s1={s1}, s2={s2}\n");

            Console.WriteLine("=== Завдання 2. PriorityQueue ===");
            var pq = new PriorityQueue<string>();
            pq.Enqueue("низький", 1);
            pq.Enqueue("високий", 10);
            pq.Enqueue("середній", 5);
            Console.WriteLine("Вміст: " + pq);
            Console.WriteLine("Peek: " + pq.Peek());
            Console.WriteLine("Dequeue: " + pq.Dequeue());
            Console.WriteLine();

            Console.WriteLine("=== Завдання 3. RingQueue ===");
            var rq = new RingQueue<int>(3);
            rq.Enqueue(1); rq.Enqueue(2); rq.Enqueue(3);
            Console.WriteLine($"IsFull={rq.IsFull}, Count={rq.Count}");
            Console.WriteLine("Dequeue: " + rq.Dequeue());
            rq.Enqueue(4);
            Console.WriteLine($"Peek={rq.Peek()}, Count={rq.Count}\n");

            Console.WriteLine("=== Завдання 4. SinglyLinkedList ===");
            var sll = new SinglyLinkedList<int>();
            sll.AddLast(10); sll.AddLast(20); sll.AddFirst(5);
            Console.WriteLine("Список: " + string.Join(", ", sll.AsEnumerable()));
            Console.WriteLine($"First={sll.First}, Last={sll.Last}, Count={sll.Count}");
            sll.Remove(10);
            Console.WriteLine("Після Remove(10): " + string.Join(", ", sll.AsEnumerable()) + "\n");

            Console.WriteLine("=== Завдання 5. DoublyLinkedList ===");
            var dll = new DoublyLinkedList<string>();
            dll.AddLast("A"); dll.AddLast("B"); dll.AddFirst("Z");
            Console.WriteLine("Прямо: " + string.Join(", ", dll.AsEnumerable()));
            Console.WriteLine("Зворотно: " + string.Join(", ", dll.AsEnumerableReverse()) + "\n");

            Console.WriteLine("=== Завдання 6. FindMedian ===");
            var nums1 = new[] { 5, 2, 9, 1, 6 };
            Console.WriteLine("Медіана [5,2,9,1,6] = " + FindMedian(nums1));

            var strs1 = new[] { "apple", "banana", "cherry", "date", "fig" };
            Console.WriteLine("Медіана рядків (непарна) = " + FindMedian(strs1));

            var nums2 = new[] { 4.0, 1.0, 7.0, 9.0, 3.0, 8.0 };
            Console.WriteLine("Медіана [4,1,7,9,3,8] = " + FindMedianNumeric(nums2));

            var strs2 = new[] { "apple", "banana", "cherry", "date" };
            Console.WriteLine("Медіана рядків (парна) = " + FindMedian(strs2));

            try
            {
                FindMedian(Array.Empty<int>());
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Виняток: " + ex.Message);
            }
        }
    }
}

