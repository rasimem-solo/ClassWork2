using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace ClassWork2
{   
    public interface IVehicle
    {
        public void Start();
        public void Stop();
    }
    internal class Car : IVehicle
    {
        public void Start()
        {
            Console.WriteLine("The car started");
        }

        public void Stop()
        {
            Console.WriteLine("The car stoped");
        }
    }
}
