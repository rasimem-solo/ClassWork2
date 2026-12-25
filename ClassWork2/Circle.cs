using System;
using System.Collections.Generic;
using System.Text;

namespace ClassWork2
{
    public interface IShape
    {
        public void CalculateArea();
    }
    internal class Circle : IShape
    {
        public int Radius { get; set; } = 4;
        public double pi = Math.PI;
        public void CalculateArea()
        {
            Console.WriteLine($"The Area is: {Radius * Radius * pi}");
        }
    }
    internal class Rectangle
    {
        public int SideA { get; set; } = 7;
        public int SideB { get; set; } = 8;
        public void CalculateArea()
        {
            Console.WriteLine($"The Area is: {SideA * SideB}");
        }
    }
}
