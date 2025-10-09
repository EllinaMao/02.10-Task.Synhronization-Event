using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task1
{
    public class Calculator
    {
        public static List<int> CalculateSumm(List<Point> numbers)
        {
            List<int> results = new List<int>();
            foreach (var point in numbers)
            {
                results.Add(point.a + point.b);
            }
            return results;
        }
        public static List<int> CalculateMultiplication(List<Point> numbers)
        {
            List<int> results = new List<int>();
            foreach (var point in numbers)
            {
                results.Add(point.a * point.b);
            }
            return results;
        }
    }
}
