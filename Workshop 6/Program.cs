
using System.Diagnostics;
using Workshop_6;
using static Workshop_6.Built_in_Delegate;
using static Workshop_6.CustomDelegate;
using static Workshop_6.LINQ_Basics;
using static Workshop_6.LINQ_Operator;
using static Workshop_6.LINQ_TravelCompany;


namespace Workshop6{
    internal class Program
    {
        static void Main(string[] args)
        {

            //Task 1
            Console.WriteLine("----------------------------------Expression Bodied Members Task 1---------------------------------------------");
            AreaOfRectangle areaOfRectangle = new AreaOfRectangle();
            areaOfRectangle.Length=10;
            areaOfRectangle.Breadth=8;
            Console.WriteLine("Area of Rectangle:" + areaOfRectangle.GetArea());
            Console.WriteLine("Show Details:" + areaOfRectangle.ShowDetails());
            
            Console.WriteLine();


            //Task 2----
            Console.WriteLine("------------------------------------------Custom Delegate Task 2------------------------------------------------");
            Calculate calculate1 = Add;
            calculate1 = Subtract;

            Console.WriteLine("Addition:" + calculate1(20, 10));
            Console.WriteLine("Subtraction:" + calculate1(10, 5));
            Console.WriteLine();

            DiscountStrategy calculate2 = SeasonalDiscount;
            calculate2 = FestiveDiscount;
            calculate2 = NoDiscount; 
       
            Console.WriteLine("SeasonalDiscount:" + calculate2(1000));
            Console.WriteLine("FestiveDiscount:" + calculate2(1000));
            Console.WriteLine("NoDiscount:" + calculate2(1000));
            Console.WriteLine();

            //Task 2.2

            Console.WriteLine("Festive Discount on 1000 is:" + CalculateFinalPrice(1000, FestiveDiscount));
            Console.WriteLine("Seasonal Discount on 1000 is:" + CalculateFinalPrice(1000, SeasonalDiscount));
            Console.WriteLine("No Discount on 1000 is:" + CalculateFinalPrice(1000, NoDiscount));
            Console.WriteLine();

            //Task 2.3

            Console.WriteLine("Final Price after 30% Discount Granted: " + CalculateFinalPrice(1000, p => p * 0.70));
            
            
            Console.WriteLine();

            //Task 3
            Console.WriteLine("---------------------------------------------Built-in Delegate Task 3---------------------------------------------");

            int[] nums = { 5, 10, 15, 20, 25 };

            Console.Write("Even: ");
            ProcessNumbers(nums, n => n % 2 == 0);

            Console.Write(">10: ");
            ProcessNumbers(nums, n => n > 10);
            
            Console.WriteLine();


            //Task 4
            Console.WriteLine("--------------------------------------------------LINQ Basics Task 4-----------------------------------------------");

            // Projection

            List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };
            var squared = numbers.Select(n => n * n).ToList();
            Console.WriteLine("Squares Numbers: " + string.Join(", ", squared));
            Console.WriteLine();

            // Filtering

            List<Book> books = new List<Book>
            {
                new Book { Title = "C#", Price = 900 },
                new Book { Title = "Application Development", Price = 1200 },
                new Book { Title = "Java", Price = 1500 }
            };
           
            var expensive = books.Where(b => b.Price > 1000).ToList();
            Console.WriteLine($"Books priced above Rs1000: {expensive.Count}");
            Console.WriteLine();


            // Sorting

            List<Student> students = new List<Student>
            {
                new Student { Name = "Astha" },
                new Student { Name = "Aashika" },
                new Student { Name = "Yogesh" },
                new Student { Name = "Christopher" },
                new Student { Name = "Anmol" },
                new Student { Name = "Ishwor" },
                new Student { Name = "Anshu" }
            };
            
            var sorted = students.OrderBy(s => s.Name).ToList();
            Console.WriteLine("Sorted students alphabetically for AAA scholarship: " + string.Join("| ", sorted.Select(s => s.Name)));
            
            Console.WriteLine();



            //Task 5
            Console.WriteLine("-------------------------------------------------LINQ Operator Task 5-----------------------------------------------");

            var cashiers = new List<CashierSales>
            {
                new CashierSales { CashierName = "Rishab", SalesAmount = 5000 },
                new CashierSales { CashierName = "Yogesh", SalesAmount = 7000 }
            };

            Console.WriteLine($"Total Cashiers: {cashiers.Count}");
            Console.WriteLine($"Total Sales: {cashiers.Sum(c => c.SalesAmount)}");
            Console.WriteLine($"Highest: {cashiers.Max(c => c.SalesAmount)}");
            Console.WriteLine($"Lowest: {cashiers.Min(c => c.SalesAmount)}");
            Console.WriteLine($"Average: {cashiers.Average(c => c.SalesAmount)}");
            Console.WriteLine();


            // Quantifiers
            var applicants = new List<Applicant>
            {
                new Applicant { Name = "Astha", Age = 20 },
                new Applicant { Name = "Yuna", Age = 17 }
            };

            Console.WriteLine($"Any applicant under 18? {applicants.Any(a => a.Age < 18)}");
            Console.WriteLine($"All applicant above 16? {applicants.All(a => a.Age > 16)}");
            Console.WriteLine();


            // Element Operators
            var songs = new List<Song>
            {
                new Song { Title = "Tum hi ho", DurationSeconds = 180 },
                new Song { Title = "Kabhi Yaado Mein Aao", DurationSeconds = 250 },
                new Song { Title = "Maya garnu La", DurationSeconds = 500 }
            };

            Console.WriteLine($"First Song: {songs.First().Title}");
            Console.WriteLine($"Last Song: {songs.Last().Title}");
            Console.WriteLine($"Song >4min: {songs.First(s => s.DurationSeconds > 240).Title}");
            var longSong = songs.FirstOrDefault(s => s.DurationSeconds > 600);
            Console.WriteLine($"Song >10min: {(longSong?.Title ?? "No song longer than 10 minutes found.")}");
            
            Console.WriteLine();


            //Task 6
            Console.WriteLine("--------------------------------------------LINQ Travel Company Task 6------------------------------------------------");

            Console.WriteLine();
            var bookings = new List<TourBooking>
            {
                new TourBooking { CustomerName = "Astha", Destination = "Darjeeling", Price = 75000, DurationInDay = 7, IsInternational = true },
                new TourBooking { CustomerName = "Yogesh", Destination = "Pokhara", Price = 80000, DurationInDay = 6, IsInternational = true },
                new TourBooking { CustomerName = "Christopher", Destination = "Chitwan", Price = 60000, DurationInDay = 10, IsInternational = false },
                new TourBooking { CustomerName = "Aashika", Destination = "Kathmandu", Price = 50000, DurationInDay = 2, IsInternational = false }
            };

            // Filtering
            var filtered = bookings
                .Where(b => b.Price > 10000 && b.DurationInDay > 4)
                .ToList();

            // Project and sorting
            var report = filtered
                .Select(b => new
                {
                    b.CustomerName,
                    b.Destination,
                    Category = b.IsInternational ? "International" : "Domestic",
                    b.Price
                })
                .OrderBy(r => r.Category) 
                .ThenBy(r => r.Price)
                .ToList();


            // Displaying the result
            Console.WriteLine("| {0,-20} | {1,-15} | {2,-15} | {3,12} |", "CustomerName", "Destination", "Category", "Price");
            Console.WriteLine(new string('-', 75));

            foreach (var item in report)
            {
                Console.WriteLine("| {0,-20} | {1,-15} | {2,-15} | Rs.{3,8:N2} |",item.CustomerName, item.Destination, item.Category, item.Price);
            }
        }

    }
        
}



