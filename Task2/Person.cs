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
            Name = string.Empty;
            DesiredBusNumber = 0;
        }
        public void randomPerson(int? desiredBuss = null, int min = 100, int max = 200)
        {
            var values = Enum.GetValues(typeof(Names));
            Name = values.GetValue(r.Next(values.Length))!.ToString()!;
            desiredBuss ??= r.Next(min, max);
            DesiredBusNumber = desiredBuss.Value;
        }
        public Person(string name, int desiredBusNumber)
        {
            Name = name;
            DesiredBusNumber = desiredBusNumber;
        }

        public override string ToString()
        {
            return $"{Name} (ждёт автобус №{DesiredBusNumber})";
        }
    }
}
