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

        public void RandonPeopleComing(int min, int max, int minBuss = 100, int maxBuss = 200)
        {
            int count = r.Next(min, max);
            var new_person = new List<Person>();
            lock (_peopleLock)
            {
                for (int i = 0; i < count; i++)
                {
                    var people = new Person();
                    people.GerenateRandomPerson(minBuss, maxBuss);
                    new_person.Add(people);
                }
                People.AddRange(new_person);
                Console.WriteLine($"На остановку пришли люди - {count}"); 
            }
        }

        public virtual void OnBusArrived(object? sender, BusStopEventArgs e)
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


        }

        public override string ToString() => $"{Name} (в очереди: {People.Count})";
    }
}
