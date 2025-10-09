using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task1
{
    public class NumbersGenerator
    {
        public static List<Point> GenerateNumbers(int count , int minValue , int maxValue , Random? rd = null)
        {
            rd ??= new Random();
            List<Point> numbers = new List<Point>();
            for (int i = 0; i < count; i++)
            {
                int a = rd.Next(minValue , maxValue + 1);
                int b = rd.Next(minValue , maxValue + 1);
                numbers.Add(new Point(a , b));
            }
            return numbers;
        }
    }
}
