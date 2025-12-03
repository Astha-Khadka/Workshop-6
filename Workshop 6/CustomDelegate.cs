using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Workshop_6
{
    internal class CustomDelegate
    {
        //Calculate Delegate
        public delegate int Calculate(int num1, int num2);

        public static int Add(int num1, int num2) => num1 + num2;

        public static int Subtract(int num1, int num2) => num1 - num2;


        //Discount Strategy Delegate
        public delegate double DiscountStrategy(double price);

        public static double SeasonalDiscount(double price) => price * 0.80;

        public static double FestiveDiscount(double price) => price * 0.90;

        public static double NoDiscount(double price) => price;

        //This is a Method for Task 2.1 to Calculate Final Price
        public static double CalculateFinalPrice(double orginalPrice, DiscountStrategy strategy)
        {
            return strategy(orginalPrice);
        }


    }
}
