using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace examplecode
{
    public class Class1
    
    {
        public class Person
        {
            public string Name;
            public int Age;
            public string Email;

            public string GetDetails()
            {
                return $"Name: {Name}, Age: {Age}, Email: {Email}";
            }
        }
    }

}

