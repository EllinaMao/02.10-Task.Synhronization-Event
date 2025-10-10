namespace Task2
{
    enum Names
    {
        Алексей, Мария, Дмитрий, Ольга, Иван, Анна,
        Сергей, Елена, Николай, Татьяна, Павел, Екатерина,
        Андрей, Наталья, Артём, Ирина, Михаил, Юлия,
        Вадим, Ксения, Александр, Вероника, Роман, Алина,
        Евгений, Виктория, Глеб, Полина, Степан, София, Александра
    }

    public class Person
    {
        private static readonly Random r = new Random();
        public string Name { get; set; }
        public int DesiredBusNumber { get; set; }

        public Person()
        {
            var values = Enum.GetValues(typeof(Names));
            Name = values.GetValue(r.Next(values.Length))!.ToString()!;
            DesiredBusNumber = 0;
        }
        public Person(string name, int desiredBuss)
        {
            Name = name;
            DesiredBusNumber = desiredBuss;
        }
        public void GerenateRandomPerson(int min, int max)
        {
            var desiredBuss = r.Next(min, max);
            DesiredBusNumber = desiredBuss;
        }

        public override string ToString()
        {
            return $"{Name} (ждёт автобус №{DesiredBusNumber})";
        }
    }
}
