using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Adv_01
{
    //Q16: What is contravariance? Explain the 'in' keyword.

    internal interface IConsumer<in T>
    {
        void Consume(T item);
    }
}