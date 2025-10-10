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

            // Поток добавления людей
            var peopleTask = Task.Run(() =>
            {
                while (!token.IsCancellationRequested)
                {
                    stop.PeopleComing(1, 50);
                    Console.WriteLine($"На остановке {stop.Name} теперь {stop.People.Count} человек");
                    Thread.Sleep(1000);
                }
            }, token);

            // Поток движения автобусов
            var busTask = Task.Run(() =>
            {
                while (!token.IsCancellationRequested)
                {
                    var bus = new Bus(175, 50);
                    bus.StopReached += stop.OnBusArrived;
                    Thread.Sleep(2000);
                    bus.GoToStop(stop);
                    bus.PrintPassengers();
                    Console.WriteLine($"Осталось на остановке: {stop.People.Count}");
                    Console.WriteLine("=========================================");
                }
            }, token);

            // Ждем нажатие клавиши
            Console.ReadKey();
            cts.Cancel(); // останавливаем все потоки
            Console.WriteLine("\nСимуляция остановлена.");

            // Дожидаемся завершения задач
            Task.WaitAll(peopleTask, busTask);
        }
    }
}
