using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task2;

namespace Task3
{
    public class PersonTask3 : Person
    {
        public int DesiredBusNumber { get; set; }
        public PersonTask3() : base()
        {
            DesiredBusNumber = 0;
        }
        public PersonTask3(string name, int desiredBusNumber):base(name)
        {
            DesiredBusNumber = desiredBusNumber;
        }
        public override void randomPerson(int min, int max)
        {
            base.randomPerson(min, max);
            DesiredBusNumber = r.Next(min, max);
        }
        public void randomPerson(int bus, int min, int max)
        {
            base.randomPerson(min, max);
            DesiredBusNumber = bus;
        }

        public override string ToString()
        {
            return $"{Name} ждёт автобус №{DesiredBusNumber}";
        }

    }
}