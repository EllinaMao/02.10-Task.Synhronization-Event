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
        public string Name { get; set; }
        public string BussStopToLeave { get; set; }
        public Person()
        {
            var values = Enum.GetValues(typeof(Names));
            var r = new Random();
            Name = values.GetValue(r.Next(values.Length))!.ToString()!;
            BussStopToLeave = string.Empty;//to do later

        }

        public Person(string bussStop)
        {
            var values = Enum.GetValues(typeof(Names));
            var r = new Random();
            Name = values.GetValue(r.Next(values.Length))!.ToString()!;
            BussStopToLeave = bussStop; //to do later
        }

    }
}