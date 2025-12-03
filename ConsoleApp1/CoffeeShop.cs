using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class CoffeeShop
    {
        private double coffeePrice;
        private double sandwichPrice;

        public CoffeeShop(double coffeePrice, double sandwichPrice)
        {
            this.coffeePrice = coffeePrice;
            this.sandwichPrice = sandwichPrice;
        }

        public double CalculateTotal(bool wantsCoffee, bool wantsSandwich)
        {
            double total = 0;
            if (wantsCoffee)
                total += coffeePrice;
            if (wantsSandwich)
                total += sandwichPrice;
            return total;
        }

        public void UpdateMenu(double newCoffeePrice, double newSandwichPrice)
        {
            coffeePrice = newCoffeePrice;
            sandwichPrice = newSandwichPrice;
        }
    }
}
