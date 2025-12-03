using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Workshop_6
{
    internal class AreaOfRectangle
    {
        private double length;
        private double breadth;

        public double Length
        {
            get => length; set => length = value;
        }
        public double Breadth
        {
            get => breadth; set => breadth = value;
        }

        public double GetArea() => length + breadth;

        public string ShowDetails() => $"Length: {length}, Breadth: {breadth}";
    }
}
