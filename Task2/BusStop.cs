using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task2
{
    public class BusStop : EventArgs, IBusStopName
    {
         public string Name { get; }
        public List<Person> People { get; set; }

        public BusStop(string name)
        {
            Name = name;
            People = new List<Person>();
        }

        public void OnBusArrived(object? sender, BusStopEventArgs e)
        {
            if (sender is Bus bus)
                BussArrived(bus);
        }

        public void BussArrived(Bus bus)
        {
            Console.WriteLine($"🚌 Автобус {bus.Number} прибыл на остановку {Name}");

            var readyToBoard = People.Where(p => p.DesiredBusNumber == bus.Number).ToList();

            foreach (var person in readyToBoard)
            {
                if (bus.NewPersonEntered(person))
                {
                    People.Remove(person);
                }
                else
                {
                    Console.WriteLine("Автобус переполнен!");
                    break;
                }
            }

            Console.WriteLine($"На остановке осталось {People.Count} человек.");
        }

        public override string ToString() => $"{Name} (в очереди: {People.Count})";
    }
    }
}
