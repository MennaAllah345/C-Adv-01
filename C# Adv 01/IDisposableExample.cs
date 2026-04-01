using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Adv_01
{
    //Q10:  What is the interface constraint? Write an example.
    internal class IDisposableExample<T> where T : IDisposable
    {
        public void DisposeItem(T item)
        {
            item.Dispose();
        }
    }
}
