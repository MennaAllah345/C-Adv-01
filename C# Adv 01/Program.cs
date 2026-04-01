using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Adv_01
{
    internal class Program
    {
        #region Q4: Generic method (Swap<T>)
        //public static void Swap<T>(ref T a, ref T b)
        //{
        //    T temp = a;
        //    a = b;
        //    b = temp;
        //}
        #endregion

        #region Q5:
        //Q5: Write a generic method FindMax<T> that finds maximum value
        //public static T FindMax<T>(T a, T b) where T : IComparable<T>
        //{
        //    return a.CompareTo(b) > 0 ? a : b;
        //}

        #endregion
        static void Main(string[] args)
        {
            #region Q1:

            //Q1: What is a generic class? Why use generics?
            //A generic class is a class that works with any data type using a placeholder type (like <T>).

            //Why use generics?
            //- Code reusability
            //- Type safety(no casting needed)
            //- Better performance
            #endregion

            #region Q11: What is the base class constraint? Write an example.
            //AnimalShelter<Cat> catShelter = new();

            //catShelter.Add(new Cat("aaa"));
            //catShelter.Add(new Cat("bbb"));

            #endregion

            #region Q13:

            //Q13: What does the 'default' keyword do in generics?
            //Returns the default value of type T =>0 for int & null for reference types
            //T value = default(T);

            #endregion

            #region Q15:
            //Q15: What is covariance? Explain the 'out' keyword.
            //- Covariance allows returning a more derived type.
            //-Out keyword is used for output(return values only).
            //EX:-
            //public interface IProducer<out T>
            //{
            //    T Get();
            //}
            #endregion

            #region Q17:
            //Q17: What is the difference between covariance and contravariance?
            //Covariance(out) → used for return types
            //Contravariance(in) → used for input parameters
            #endregion

            #region Q18:
            //Q18: How do static members work in generic types?

            //Static members NOT shared across all generic types
            //Static members are shared only within the same type
            #endregion


        }
    }
}
