namespace Task2
{
    internal class Program
    {
        /*
       Завдання 2
Створіть імітацію роботи автобусної кінцевої зупинки за день. 
        Кількість автобусів і їхній розмір за величиною перевезених пасажирів фіксований. 
        Число людей на зупинці вибирається випадковим чином. 
        Нове отримане значення потрібно додавати до вже наявної кількості на зупинці. 
При приході автобуса кількість людей на зупинці зменшується, оскільки автобус заповнюється пасажирами. 
        Однак, кількість пасажирів в автобусі не може бути більшою за максимальне значення.
        Люди, які не помістилися в автобус, залишаються на кінцевій і чекають наступного автобуса. 
        У рамках цієї задачі вважаємо, що за маршрутом, у нас їздить автобус тільки з одним номером. 
        Наприклад, автобус номер 175. 
        Використовуйте механізм потоків і подій. 
        Якщо вам необхідно, використовуйте й інші механізми синхронізації
*/
        static void Main(string[] args)
        {
            Console.WriteLine("Нажмите любую кнопку что бы остановить работу\n\n\n");
            /*ОЧЕНЬ ЗАБИТАЯ ОСТАНОВОЧКА*/
            var stop = new BusStop("Дерибасовская", true);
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
                        stop.RandonPeopleComing(1, 4);
                        Thread.Sleep(2000);
                    }
                }
            }, token);

            // Поток движения автобусов
            var busTask = Task.Run(() =>
            {
                while (!token.IsCancellationRequested)
                {

                    var bus = new Bus(175, 15);
                    bus.StopReached += stop.OnBusArrived;

                    manualPause.Reset();
                    lock (stopLock)        // блокировка доступа к списку пассажиров
                    {
                        Console.WriteLine($"На остановке {stop.Name} людей - {stop.People.Count}");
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
