using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Workshop_6
{
    internal class Built_in_Delegate
    {
        public static void ProcessNumbers(int[] numbers, Func<int, bool> condition)
        {
            foreach (var n in numbers)
                if (condition(n))
                    Console.Write(n + " ");
            Console.WriteLine();
        }
    }
}
