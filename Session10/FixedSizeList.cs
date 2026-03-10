using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Session10
{
    internal class FixedSizeList<T>
    {
        public T[] Items { get; set; }
        public int Capacity { get; set; }
        public int Count { get; set; }
        public FixedSizeList(int capacity)
        {
            Capacity = capacity;
            Items = new T[capacity];
            Count = 0;
        }
        public void Add(T item)
        {
            if (Count < Capacity)
            {
                Items[Count] = item;
                Count++;
            }
            else
            {
                throw new Exception("List is full");
            }
        }
        public T Get(int index)
        {
            if (index >= 0 && index < Count)
            {
                return Items[index];
            }
            else
            {
                throw new Exception("Index out of range");
            }
        }
        
    }
}
    

