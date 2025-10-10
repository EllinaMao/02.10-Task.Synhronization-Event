using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task2;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Task3
{
    public class BusStopT3 : BusStop
    {
        public BusStopT3(string name, bool isLastStop = false) : base(name, isLastStop)
        {

        }
        public override void OnBusArrived(object? sender, BusStopEventArgs e)
        {
            if (sender is BusT3 bus)
                BussArrived(bus);
        }

        public void BussArrived(BusT3 bus)
        {
            List<Person> peopleToBoard;
            int boarded = 0;
            lock (_peopleLock)
            {
                peopleToBoard = People.Where(p => p.DesiredBusNumber == bus.Number).ToList();
            }

            foreach (Person person in peopleToBoard)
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
    }
}
