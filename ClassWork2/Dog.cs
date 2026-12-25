using System;
using System.Collections.Generic;
using System.Text;


namespace ClassWork2
{
    internal interface IAnimal
    {
        public void MakeSound();
    }
    internal class Dog : IAnimal
    {
        public void MakeSound()
        {
            Console.WriteLine("Dog barks");
        }
    }
}
