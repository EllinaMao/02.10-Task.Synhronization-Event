using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Task1
{

    internal class Program
    {

        static void Main(string[] args)
        {
            /*
            * 
            * Події. Критичні секції
            Завдання 1
            Створіть додаток, що використовує механізм подій. Створіть у коді додатка кілька потоків. 
            Перший потік генерує і зберігає у файл деяку кількість пар чисел.
            Другий потік очікує завершення генерації, після чого підраховує суму кожної пари. Результат записується у файл. 
            Третій потік теж очікує завершення генерації, після чого підраховує добуток кожної пари. Результат записується у файл.*/

            Random rd = new Random();
            var length = rd.Next(10 , 300);
            List<Point> numbers = new List<Point>();
            var task = Task.Run(() =>
            {
                Console.WriteLine("Поток " + Thread.CurrentThread.ManagedThreadId);
                numbers = NumbersGenerator.GenerateNumbers(length , 1 , 100 , rd);
                Filework.WriteInFile("pair" , numbers);
            }
            );
            var task2 = task.ContinueWith(summ =>
            {
                Console.WriteLine("Поток " + Thread.CurrentThread.ManagedThreadId);
                var sum = Calculator.CalculateSumm(numbers);
                Filework.WriteInFile("sum" , sum);
            }
            );
            var task3 = task.ContinueWith(multi =>
            {
                Console.WriteLine("Поток " + Thread.CurrentThread.ManagedThreadId);
                var multi_ = Calculator.CalculateMultiplication(numbers);
                Filework.WriteInFile("multi" , multi_);
            });

            Task.WaitAll(task , task2 , task3);// ожидание завершения всех задач. 
            Console.WriteLine("Готово");
            ////Without ContinueWith
            var manualPause = new ManualResetEvent(false);

            var taskNoContinue = Task.Run(() =>
            {
                Console.WriteLine("Поток " + Thread.CurrentThread.ManagedThreadId);
                numbers = NumbersGenerator.GenerateNumbers(length , 1 , 100 , rd);
                Filework.WriteInFile("pairManual" , numbers);
                manualPause.Set();
            }
);
            var taskNoContinue2 = Task.Run(() =>
            {
                manualPause.WaitOne();
                Console.WriteLine("Поток " + Thread.CurrentThread.ManagedThreadId);
                var sum = Calculator.CalculateSumm(numbers);
                Filework.WriteInFile("sumManual" , sum);
            }
            );
            var taskNoContinue3 = Task.Run(() =>
            {
                manualPause.WaitOne();
                Console.WriteLine("Поток " + Thread.CurrentThread.ManagedThreadId);
                var multi_ = Calculator.CalculateMultiplication(numbers);
                Filework.WriteInFile("multiManual" , multi_);
            });
            Task.WaitAll(taskNoContinue , taskNoContinue2 , taskNoContinue3);// ожидание завершения всех задач. 
            Console.WriteLine("Готово");



        }
    }
}
