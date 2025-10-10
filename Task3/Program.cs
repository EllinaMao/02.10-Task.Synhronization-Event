using Task2;
namespace Task3
{
    internal class Program
    {
        /*
Завдання 3
Додайте можливість роботи автобусів із різними номерами. Кожен пасажир приходить на зупинку з бажанням сісти в автобус певного номера. Якщо приходить автобус іншого номера, пасажир залишається на зупинці.
*/
        static void Main(string[] args)
        {
            Random r = new Random();
            Console.WriteLine("Нажмите любую кнопку что бы остановить работу\n\n\n");
            var stop = new BusStop("Дерибасовская", true);
            var newPeople = Task.Run(() =>
            {
                while (true)
                {
                    /*Внутри конструктора человека рандомный генератор*/
                    stop.PeopleComing(1, 50);
                    Console.WriteLine($"На остановке {stop.Name} теперь {stop.People.Count} человек");
                    Thread.Sleep(1000);
                }
            });
            /*БЕСКОНЕЧНЫЙ АВТОБУС ПО МАРШТУРУ ПОЕХАЛ*/
            var busMoving = Task.Run(() =>
            {
                while (true)
                {

                    var bus = new Bus(175, 50);
                    bus.StopReached += stop.OnBusArrived;
                    Thread.Sleep(2000);
                    bus.GoToStop(stop);
                    bus.PrintPassengers();
                    Console.WriteLine($"Осталось на остановке: {stop.People.Count}");

                }
            });
            Console.ReadLine();
        }
    }
}
