using Task2;
using Task3;

namespace Task4AddingRoute
{
    /*Завдання 4
Модифікуйте додаток, зробивши зупинку не кінцевою. Це означає, що автобус може приїхати на зупинку з якоюсь кількістю пасажирів на борту.*/
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Нажмите любую кнопку что бы остановить работу\n\n\n");

            var cts = new CancellationTokenSource();
            var token = cts.Token;
            object stopLock = new object();
            var manualPause = new ManualResetEvent(true); // true = не блокирует

            var stop1 = new BusStopT3("Приморская");
            var stop2 = new BusStopT3("Пушкинская");
            var stop3 = new BusStopT3("Дерибасовская", true);

            var route = new List<BusStopT3> { stop1, stop2, stop3 };

            var bus1 = new BusT3(175, 10);
            var bus2 = new BusT3(176, 10);
            var bus3 = new BusT3(177, 10);

            var busList = new List<BusT3> { bus1, bus2, bus3 };


            foreach (var stop in route)
            {
                foreach (var bus in busList)
                {
                    bus.StopReached += stop.OnBusArrived;
                }
            }
            ///////////////////////////////////////////////////////////////////
            // Поток добавления людей, блокируется когда приходят автобусы
            var peopleTask = Task.Run(() =>
            {
                var rnd = new Random();
                while (!token.IsCancellationRequested)
                {
                    manualPause.WaitOne(); // ждём пока не разрешено
                    lock (stopLock)
                    {
                        foreach (var s in route.Where(r => !r.IsLastStop))
                        {
                            s.RandonPeopleComing(1, 4, 175, 177); // люди ждут автобусы с номерами 175-177
                        }
                    }
                    Thread.Sleep(2000);
                }
            }, token);

            var busTask = Task.Run(() =>
            {
                while (!token.IsCancellationRequested)//
                {
                    foreach (var bus in busList)
                    {
                        foreach (var stop in route)
                        {
                            manualPause.Reset();
                            lock (stopLock)
                            {
                                Console.WriteLine($"На остановке {stop.Name} - {stop.People.Count} человек");
                                bus.ArriveAtStopRoute(stop);
                                Console.WriteLine($"Осталось на остановке: {stop.People.Count}");
                                Console.WriteLine("=========================================");

                            }
                            manualPause.Set();
                            Thread.Sleep(2000);
                        }
                    }
                }
            }, token);

            // Ожидание завершения
            Console.ReadKey();
            cts.Cancel();
            Task.WaitAll(peopleTask, busTask);
            Console.WriteLine("\nСимуляция остановлена.");
            cts.Dispose();

        }
    }
}






