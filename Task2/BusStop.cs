using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task2
{
    public class BusStop : IBusStopName
    {
        private readonly Random r = new Random();
        public string Name { get; }
        public List<Person> People { get; set; }
        public bool IsLastStop { get; set; }

        public BusStop(string name, bool isLastStop = false)
        {
            Name = name;
            People = new List<Person>();
            IsLastStop = isLastStop;
        }

        public void PeopleComing(int? bus = null, int min = 1, int max = 10)
        {
            int count = r.Next(min, max);
            for (int i = 0; i < count; i++)
            {
                var person = new Person();
                person.randomPerson(bus);
                People.Add(person);
            }
        }
        public void OnBusArrived(object? sender, BusStopEventArgs e)
        {
            if (sender is Bus bus)
                BussArrived(bus);
        }

        public void BussArrived(Bus bus)
        {
            var people = People.Where(p => p.DesiredBusNumber == bus.Number).ToList();
            Console.WriteLine($"{Name}: людей на остановке — {People.Count} (ждут {bus.Number}: {people.Count})");

            foreach (var person in people)
            {
                if (bus.NewPersonEntered(person))
                {
                    //Console.WriteLine($"{person.Name} сел в автобус {bus.Number}");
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
