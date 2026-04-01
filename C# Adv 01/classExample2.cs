using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Adv_01
{
    //Q8: What is the 'class' constraint? Write an example.
    internal class classExample2<T> where T : class
    {
        public T Value;
    }
}
