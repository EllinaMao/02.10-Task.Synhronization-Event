using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task2;

namespace Task3
{
    public class BusT3 : Bus
    {
        private static readonly Random rand = new Random();

        public BusT3(int number = 0, int capacity = 0) : base(number, capacity)
        {
        }

        public void GenerateRandomBussNumber(int min, int max)
        {
            Number = rand.Next(min, max);
        }

        public void ArriveAtStopRoute(BusStopT3 stop)
        {
            Console.WriteLine($"Автобус {Number} прибыл на {stop.Name}");
            // Сажаем пассажиров на остановке
            OnStopReached(new BusStopEventArgs(stop.Name));

            // Высадка на конечной
            if (stop.IsLastStop && PeopleInTheBus.Count > 0)
            {
                lock (lockPeople_)
                {
                    Console.WriteLine($"Автобус {Number} высаживает {PeopleInTheBus.Count} пассажиров на конечной {stop.Name}");
                    PeopleInTheBus.Clear();
                }
            }

        }
    }
}
