using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.Generics
{
    internal class Stack<T>
    {
        private List<T> stack = [];
        public int Count { get => stack.Count;  }
        public void Queue(T element) { stack.Add(element); }
        public T Dequeue() {
            if (Count == 0);
            T last = stack.Last();
            stack.Remove(last);
            return last;
        }
        public T Peek() => stack.Last();

    }
}
