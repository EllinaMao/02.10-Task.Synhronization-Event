namespace Task2
{
    enum Names
    {
        Алексей,
        Мария,
        Дмитрий,
        Ольга,
        Иван,
        Анна,
        Сергей,
        Елена,
        Николай,
        Татьяна,
        Павел,
        Екатерина,
        Андрей,
        Наталья,
        Артём,
        Ирина,
        Михаил,
        Юлия,
        Вадим,
        Ксения,
        Александр,
        Вероника,
        Роман,
        Алина,
        Евгений,
        Виктория,
        Глеб,
        Полина,
        Степан,
        София,
        Александра,
    }
    
    public class Person
    {
        private static Random r = new Random();
        public string Name { get; set; }
        public IBusStopName Arrival { get; set; }
        public IBusStopName Destination { get; set; }

        public Person()
        {
            var values = Enum.GetValues(typeof(Names));
            Name = values.GetValue(r.Next(values.Length))!.ToString()!;
            //BussStopToLeave = //to do

        }

        public Person(IBusStopName busStopEnter, IBusStopName busStopLeave)
        {
            var values = Enum.GetValues(typeof(Names));
            Name = values.GetValue(r.Next(values.Length))!.ToString()!;
            if (busStopLeave == busStopEnter) { 
                throw new ArgumentException("Пункт назначения не может совпадать с пунктом отправления!");
            }

            Destination = busStopLeave;//еще подумать

        }

    }
}