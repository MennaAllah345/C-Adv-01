using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Adv_01
{
    //Q9: What is the 'new()' constraint? Write an example.
    internal class NewClass<T> where T : new()
    {
        public T Create()
        {
            return new T();
        }
    }
}
