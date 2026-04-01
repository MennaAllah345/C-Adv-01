using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Adv_01
{
    internal class AnimalShelter<T> where T : Animal
    {
        private List<T> _animals = new();
        public void Add(T animal)
            => _animals.Add(animal);

        public void MakeAllSnimalsSpeak()
        {
            foreach (var item in _animals)
            {
                Console.WriteLine($"{item.Name} : {item.Speak()}");
            }
        }
    }
}
