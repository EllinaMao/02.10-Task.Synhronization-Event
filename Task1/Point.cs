using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Task1
{
    public struct Point
    {
        [JsonPropertyName("A")]
        public int a { get; set; }
        [JsonPropertyName("B")]
        public int b { get; set; }

        public Point(int a , int b)
        {

            this.a = a;
            this.b = b;
        }

    }
}
