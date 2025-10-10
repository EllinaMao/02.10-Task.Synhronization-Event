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
        protected readonly object _peopleLock = new object();

        public BusStop(string name, bool isLastStop = false)
        {
            Name = name;
            People = new List<Person>();
            IsLastStop = isLastStop;
        }

        public void PeopleComing(int min, int max, int? bus = null)
        {
            int count = r.Next(min, max);
            var new_person = new List<Person>();
            for (int i = 0; i < count; i++)
            {
                new_person.Add(new Person(bus));
            }
            lock (_peopleLock)
            {
                People.AddRange(new_person);
            }
        }

        public void OnBusArrived(object? sender, BusStopEventArgs e)
        {
            if (sender is Bus bus)
                BussArrived(bus);
        }

        public void BussArrived(Bus bus)
        {
            List<Person> peopleCopy;
            int boarded = 0;

            lock (_peopleLock)
            {
                peopleCopy = People.ToList();
            }
            foreach (Person person in peopleCopy)
            {
                bool entered;
                entered = bus.NewPersonEntered(person);
                if (!entered)
                {
                    break;
                }
                lock (_peopleLock)
                {
                    People.Remove(person);
                    boarded++;
                }
            }

            Console.WriteLine($"\n=== Остановка {Name} ===");
            Console.WriteLine($"Всего людей на остановке: {People.Count}");
            Console.WriteLine($"Автобус {bus.Number} приехал!\n");

        }

        public override string ToString() => $"{Name} (в очереди: {People.Count})";
    }
}
