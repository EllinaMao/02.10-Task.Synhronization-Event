using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task2
{
    public class BussStop : IBussStopName
    {
        public string Name { get; }
        public Queue<Person> people {  get; set; }
    }
}
