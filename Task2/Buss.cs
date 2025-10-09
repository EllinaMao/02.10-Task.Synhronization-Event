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
    public class Buss: IHaveEndStop
    {
        public int Number { get; set; }
        public int Capacity { get; set; }
        public List<Person> PeopleInTheBuss { get; set; }
        public Queue<IBussStopName> BussStops { get; set; }
        public IHaveEndStop EndStop { get; set; }

        public Buss(int number , int capacity)
        {
            Number = number;
            Capacity = capacity;
            PeopleInTheBuss = new List<Person>();
        }

        public void NewPersonEntered(Person person)
        {
            if (PeopleInTheBuss.Count < Capacity)
            {
                PeopleInTheBuss.Add(person);
            }
            else
            {
                Console.WriteLine("Места нет, ждите");
            }
        }
        //это конечно не учитывает тех кто лезет без очереди, нооо...
        public Queue<Person> NewPersonEnteredRange(Queue<Person> people)
        {
            int freeSeats = Capacity - PeopleInTheBuss.Count;

            for (int i = 0; i < freeSeats && people.Count > 0; i++)
            {
                var person = people.Dequeue();
                PeopleInTheBuss.Add(person);
            }

            Console.WriteLine($"Места нет, осталось {people.Count} человек в очереди");
            return people;
        }

        public void Stop()
        {
            throw new NotImplementedException();
        }

        public void GoToNextBussStop()
        {
            
        }

    }
}