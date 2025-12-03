using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Coffee Shop System ===\n");

            // Create a coffee shop with initial prices
            CoffeeShop shop = new CoffeeShop(150, 200);

            Console.WriteLine("Initial Menu:");
            Console.WriteLine($"Coffee: Rs. {150}");
            Console.WriteLine($"Sandwich: Rs. {200}\n");

            // Test Case 1: Order with only coffee
            Console.WriteLine("Test Order 1 - M.Taha:");
            Console.WriteLine("Items: Coffee");
            double total1 = shop.CalculateTotal(true, false);
            Console.WriteLine($"Total Amount: Rs. {total1}\n");

            // Test Case 2: Order with both items
            Console.WriteLine("Test Order 2 - Saify:");
            Console.WriteLine("Items: Coffee + Sandwich");
            double total2 = shop.CalculateTotal(true, true);
            Console.WriteLine($"Total Amount: Rs. {total2}\n");

            // Update menu prices
            Console.WriteLine("Updating Menu Prices...");
            shop.UpdateMenu(180, 220);
            Console.WriteLine("New Prices:");
            Console.WriteLine($"Coffee: Rs. {180}");
            Console.WriteLine($"Sandwich: Rs. {220}\n");

            // Test Case 3: Order after price update
            Console.WriteLine("Test Order 3 - ALi:");
            Console.WriteLine("Items: Sandwich only");
            double total3 = shop.CalculateTotal(false, true);
            Console.WriteLine($"Total Amount: Rs. {total3}\n");

            // Test Case 4: Order with no items
            Console.WriteLine("Test Order 4 - Customer with no selection:");
            double total4 = shop.CalculateTotal(false, false);
            Console.WriteLine($"Total Amount: Rs. {total4}\n");

            // Test Case 5: Another order with updated prices
            Console.WriteLine("Test Order 5 - New Customer:");
            Console.WriteLine("Items: Coffee + Sandwich (with new prices)");
            double total5 = shop.CalculateTotal(true, true);
            Console.WriteLine($"Total Amount: Rs. {total5}\n");

            Console.WriteLine("=== All Test Orders Processed ===");
            Console.ReadKey();
        }
    }
}
