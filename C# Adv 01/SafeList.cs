using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Adv_01
{
    //Q14: Write a SafeList<T> that returns default when the index is invalid.

    internal class SafeList<T>
    {
        private List<T> list = new List<T>();

        public void Add(T item)
        {
            list.Add(item);
        }

        public T Get(int index)
        {
            if (index < 0 || index >= list.Count)
                return default(T);

            return list[index];
        }
}
