using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Task1
{
    public struct Point
    {
        [JsonPropertyName("A")]
        public int a { get; set; }
        [JsonPropertyName("B")]
        public int b { get; set; }

        public Point(int a, int b)
        {

            this.a = a;
            this.b = b;
        }
        
    }
    internal class Program
    {
        public static void WriteInFile(string filePath, List<Point> numbers) {
            string fileName = $"pair_{DateTime.Now:yyyyMMdd_HHmmss}.json";

            try
            {
                // Сериализация объекта в JSON
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                };

                string json = JsonSerializer.Serialize(numbers, options);

                // Сохраняем в файл в той же папке, где запускается приложение
                File.WriteAllText(fileName, json);

            }
            catch (Exception ex)
            {
                //
            }
        }
        static void Main(string[] args)
        {
            /*
            * 
            * Події. Критичні секції
            Завдання 1
            Створіть додаток, що використовує механізм подій. Створіть у коді додатка кілька потоків. Перший потік генерує і зберігає у файл деяку кількість пар чисел. Другий потік очікує завершення генерації, після чого підраховує суму кожної пари. Результат записується у файл. Третій потік теж очікує завершення генерації, після чого підраховує добуток кожної пари. Результат записується у файл.
фф            */


            /*Что нужно сделать:
            Создай три потока:
            Первый поток — генерирует несколько пар чисел (a, b) и записывает их в файл, например pairs.txt.
            Второй поток — ждёт, пока первый закончит, потом читает пары и считает сумму каждой пары, записывая результат в sums.txt.
            Третий поток — тоже ждёт, пока первый закончит, потом считает произведение каждой пары и пишет в products.txt.

            Что от тебя хотят:
            Использовать событие (ManualResetEvent или AutoResetEvent), чтобы второму и третьему потоку было понятно, когда первый закончил работу.
            При необходимости использовать lock, если данные общие.*/


            var manualPause = new ManualResetEvent(false);
            string source = Directory.GetCurrentDirectory();
            var task = Task.Run(() =>
            {
                List<Point> numbers = new List<Point>();
                Random rd = new Random();
                var number = rd.Next(10, 300);

                for (int i = 0; i < number; i++)
                {
                    var a = rd.Next();
                    var b = rd.Next();
                    numbers.Add(new Point(a, b));
                }
                lock (numbers)
                {
                    WriteInFile(source, numbers);
                };
            }

                            
            ).ContinueWith()










        }
    }
}
