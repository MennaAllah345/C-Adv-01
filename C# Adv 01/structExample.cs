using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Adv_01
{
    //Q7: What is the 'struct' constraint? Write an example.
    internal class Example1<T> where T : struct
    {
        public T Value;
    }
}
