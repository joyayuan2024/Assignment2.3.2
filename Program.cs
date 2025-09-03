using System;
namespace TipCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your total bill: ");
            decimal billTotal = decimal.Parse(Console.ReadLine());
            Console.WriteLine("Enter your tip percentage (e.g. 15 for 15%): ");
            decimal tipPercent = decimal.Parse(Console.ReadLine());

            //caculate tip and grand total
            decimal tipAmount = billTotal * (tipPercent / 100);
            decimal grandTotal = billTotal + tipAmount;

            //Display results with currency and % symbol
            Console.WriteLine($"\nBill Total: {billTotal:C}");
            Console.WriteLine($"\nTip Percentage: {tipPercent / 100:P}");
            Console.WriteLine($"\nTip Amount: {tipAmount:C}");
            Console.WriteLine($"\nGrand Total: {grandTotal:C}");
        }
    }
}