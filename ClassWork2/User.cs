using System;
using System.Collections.Generic;
using System.Text;

namespace ClassWork2
{
    public class User
    {
        public static int TotalUsers { get; private set; }

        public string Name { get; set; }

        public User(string name)
        {
            Name = name;
            TotalUsers++;
        }
    }
}