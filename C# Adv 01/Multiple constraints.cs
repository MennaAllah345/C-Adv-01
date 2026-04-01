using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Adv_01
{
    internal class Multiple_constraints<T> where T : class, IDisposable, new()
    {
        public T CreateAndDispose()
        {
            T obj = new T();
            obj.Dispose();
            return obj;
        }
    }
}
