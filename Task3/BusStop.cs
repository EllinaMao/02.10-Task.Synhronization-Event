using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task2
{
    public class BusStop : IBusStopName
    {
        public string Name { get; }
        // Очередь людей на остановке
        public Queue<Person> People { get; set; }
        public bool IsEndStop {  get; set; }

        public BusStop(string name, bool isEndStop = false)
        {
            Name = name;
            People = new Queue<Person>(); // создаём пустую очередь
            IsEndStop = isEndStop;
        }

        public override string ToString()
        {
            return $"{Name} (в очереди: {People.Count})";
        }
    }
}
