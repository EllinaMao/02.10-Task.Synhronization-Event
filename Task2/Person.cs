namespace Task2
{
    public enum Names
    {
        Алексей, Мария, Дмитрий, Ольга, Иван, Анна,
        Сергей, Елена, Николай, Татьяна, Павел, Екатерина,
        Андрей, Наталья, Артём, Ирина, Михаил, Юлия,
        Вадим, Ксения, Александр, Вероника, Роман, Алина,
        Евгений, Виктория, Глеб, Полина, Степан, София, Александра
    }

    public class Person
    {
        protected static readonly Random r = new Random();

        public string Name { get; set; }

        public Person()
        {
            Name = string.Empty;
        }
        public Person(string name)
        {
            Name = name;
        }
        public virtual void randomPerson(int min, int max)
        {
            var values = Enum.GetValues(typeof(Names));
            Name = values.GetValue(r.Next(values.Length))!.ToString()!;
        }

        public override string ToString()
        {
            return $"{Name} ждёт автобус";
        }
    }
}
