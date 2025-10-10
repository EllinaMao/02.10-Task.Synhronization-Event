using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task2;

namespace Task3
{
    public class Task3BusStop : BusStop
    {
        public new List<PersonTask3> People { get; set; }//Замена People из базового класса
        public Task3BusStop(string name, bool isLastStop = false) : base(name, isLastStop)
        {
            People = new List<PersonTask3>();
        }
        public override void PeopleComing(int min, int max)
        {
            int count = r.Next(min, max);
            for (int i = 0; i < count; i++)
            {
                var person = new PersonTask3();
                person.randomPerson(min, max);
                People.Add(person);
            }
        }
        public void PeopleComing(int bus, int min, int max)
        {
            int count = r.Next(min, max);
            for (int i = 0; i < count; i++)
            {
                var person = new PersonTask3();
                person.randomPerson(bus, min, max);
                People.Add(person);
            }
        }

        public override void BussArrived(Bus bus)
        {
            var people = People.Where(p => p.DesiredBusNumber == bus.Number).ToList();
            Console.WriteLine($"{Name}: людей на остановке — {People.Count} (ждут {bus.Number}: {people.Count})");

            foreach (var person in people)
            {
                if (bus.NewPersonEntered(person))
                {
                    Console.Write($"{person.Name} сел в автобус {bus.Number},");
                    lock (People)
                    {
                        People.Remove(person);
                    }
                }
                else
                {
                    Console.WriteLine("\nАвтобус переполнен!");
                    break;
                }
            }
            lock (People)
            {
                Console.WriteLine($"На остановке осталось {People.Count} человек.");
            }
        }




    }
}
