using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Adv_01
{ 
    //Q6: What is a generic interface? Write IRepository<T>.
    internal interface IRepository<T>
    {
        void Add(T item);
        T Get(int id);
        void Delete(int id);
    }
}
