using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Adv_01
{
    internal class Cat : Animal
    {
        public Cat(string name)
        {
            Name = name;
        }
        public override string Speak()
            => "Meow!";

    }
}
