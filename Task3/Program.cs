using System.Xml.Linq;
using Task2;
namespace Task3
{
    /*
Завдання 3
Додайте можливість роботи автобусів із різними номерами. Кожен пасажир приходить на зупинку з бажанням сісти в автобус певного номера. Якщо приходить автобус іншого номера, пасажир залишається на зупинці.

Завдання 4
Модифікуйте додаток, зробивши зупинку не кінцевою. Це означає, що автобус може приїхати на зупинку з якоюсь кількістю пасажирів на борту.*/

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Нажмите любую кнопку что бы остановить работу\n\n\n");
            /*ОЧЕНЬ ЗАБИТАЯ ОСТАНОВОЧКА*/
            var stop = new BusStopT3("Дерибасовская", true);
            var cts = new CancellationTokenSource();
            var token = cts.Token;
            object stopLock = new object();
            var manualPause = new ManualResetEvent(true); // true = изначально не блокирует


            // Поток добавления людей
            var peopleTask = Task.Run(() =>
            {
                while (!token.IsCancellationRequested)
                {
                    manualPause.WaitOne(); // ждём пока не разрешено
                    lock (stopLock)
                    {
                        stop.RandonPeopleComing(1, 4, 175, 179);
                    Console.WriteLine($"На остановке {stop.Name} теперь {stop.People.Count} человек");
                    Thread.Sleep(2000);
                    }
                }
            }, token);

            // Поток движения автобусов
            var busTask = Task.Run(() =>
            {
                while (!token.IsCancellationRequested)
                {

                    var bus = new BusT3(0, 15);
                    bus.GenerateRandomBussNumber(175, 179);

                    bus.StopReached += stop.OnBusArrived;

                    manualPause.Reset();
                    lock (stopLock)        // блокировка доступа к списку пассажиров
                    {
                        bus.GoToStop(stop);
                        bus.PrintPassengers();

                        Console.WriteLine($"Осталось на остановке: {stop.People.Count}");
                        Console.WriteLine("=========================================");
                    }
                    manualPause.Set(); // возобновление добавления людей

                    Thread.Sleep(3000);
                }
            }, token);

            Console.ReadKey();
            cts.Cancel();
            // Дожидаемся завершения задач
            Task.WaitAll(peopleTask, busTask);

            Console.WriteLine("\nСимуляция остановлена.");
            cts.Dispose();
        }
    }
}
