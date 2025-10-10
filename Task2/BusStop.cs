using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task2
{
    public class BusStop : IBusStopName
    {
        protected readonly Random r = new Random();
        public string Name { get; }
        public List<Person> People { get; set; }
        public bool IsLastStop { get; set; }

        private readonly object _peopleLock = new object();
        public BusStop(string name, bool isLastStop = false)
        {
            Name = name;
            People = new List<Person>();
            IsLastStop = isLastStop;
        }

        public virtual void PeopleComing(int min, int max)
        {
            int count = r.Next(min, max);
            var newPeople = new List<Person>();

            for (int i = 0; i < count; i++)
            {
                var person = new Person();
                person.randomPerson(min, max);
                newPeople.Add(person);
            }
            lock (_peopleLock)
            {
                People.AddRange(newPeople);
            }
        }
        public void OnBusArrived(object? sender, BusStopEventArgs e)
        {
            if (sender is Bus bus)
                BussArrived(bus);
        }

        public virtual void BussArrived(Bus bus)
        {
            var people = People.ToList();
            Console.WriteLine($"Автобус {bus.Number} подъехал к остановке {Name}");
            Console.WriteLine($"{Name}: людей на остановке — {People.Count}");

            int boardedCount = 0;

            foreach (var person in people)
            {
                if (bus.NewPersonEntered(person))
                {
                    lock (_peopleLock)
                    {
                        People.Remove(person);
                        boardedCount++;
                    }
                }
                else
                {
                    Console.WriteLine("Автобус переполнен!");
                    break;
                }
            }

            Console.WriteLine($"Посадилось: {boardedCount} человек");
            Console.WriteLine($"Осталось на остановке: {People.Count}");
        }

        public override string ToString() => $"{Name} (в очереди: {People.Count})";
    }
}
