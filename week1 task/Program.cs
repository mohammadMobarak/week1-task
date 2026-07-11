namespace week1_task
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to Islam's Carpet Cleaning Service.");
            Console.WriteLine("Please enter the number of small carptes you want to clean : ");
            int SmallCarptes = int.Parse(Console.ReadLine());
            Console.WriteLine("Please enter the number of large carptes you want to clean : ");
            int LargeCarptes = int.Parse(Console.ReadLine());
            double cost = (SmallCarptes * 25) + (LargeCarptes * 35);
            double tax = 0.06 * cost;
            double total = cost+ tax;
            Console.WriteLine();
            Console.WriteLine("Estimate for carptet cleaning service");
            Console.WriteLine($"Number of small carptes: {SmallCarptes} <--");
            Console.WriteLine($"Number of large carptes: {LargeCarptes} <--");
            Console.WriteLine($"Price per small carpte : $25");
            Console.WriteLine($"Price per large carpte : $35");
            Console.WriteLine($"Cost : ${cost}");
            Console.WriteLine($"Tax: ${tax}");
            Console.WriteLine("============================================");
            Console.WriteLine($"Total estimate: ${total}");
            Console.WriteLine("This estimate is valid for 30 days");
        }
    }
}
