using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task2
{
    /*Суть задачи

Нужно смоделировать работу одной автобусной остановки и одного автобуса (например, №175).

На остановке постоянно появляются люди (в случайном количестве).

Через определённые промежутки времени приезжает автобус.

Автобус забирает часть людей (но не больше, чем его вместимость).

Люди, которые не поместились, остаются ждать следующего автобуса.

Использовать механизм потоков и событий.*/
    public class Bus : IBusNumber
    {
        public int Number { get; set; }
        public int Capacity { get; set; }
        public List<Person> PeopleInTheBus { get; set; } = new List<Person>();
        public event EventHandler<BusStopEventArgs>? StopReached;
        protected readonly object lockPeople_ = new object();

        public Bus(int number = 0, int capacity = 0)
        {
            Number = number;
            Capacity = capacity;
        }
        public void ArriveAtStop(BusStop stop)
        {
            Console.WriteLine($"Автобус {Number} прибыл на {stop.Name}");
            StopReached?.Invoke(this, new BusStopEventArgs(stop.Name));
            PrintPassengers();
        }
        protected void OnStopReached(BusStopEventArgs e)
        {
            StopReached?.Invoke(this, e);
        }

        public bool NewPersonEntered(Person person)
        {
            if (PeopleInTheBus.Count >= Capacity)
            {
                return false;
            }

            lock(lockPeople_)
            {
            PeopleInTheBus.Add(person);
            }

            return true;
        }

        public void GoToStop(BusStop stop)
        {
            Console.WriteLine($" Автобус {Number} подъехал к остановке {stop.Name}");
            StopReached?.Invoke(this, new BusStopEventArgs(stop.Name));
        }

        public void PrintPassengers()
        {
            Console.WriteLine($"Пассажиров в автобусе {Number}: {PeopleInTheBus.Count}");
        }



    }
}