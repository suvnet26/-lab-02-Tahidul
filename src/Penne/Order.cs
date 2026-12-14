using System;
using System.Collections.Generic;
using System.Linq;

namespace Penne
{
    public class Order
    {
        private readonly List<FoodItem> items = new List<FoodItem>();

        public bool IsTakeAway { get; set; }

        public decimal TotalPrice
        {
            get { return items.Sum(item => item.Price); }
        }

        public void AddItem(FoodItem item)
        {
            items.Add(item);
            Console.WriteLine(item.Name + " added to your order.");
        }

        public void RemoveLastItem()
        {
            if (items.Count > 0)
            {
                items.RemoveAt(items.Count - 1);
            }
        }

        public void ShowOrder()
        {
            Console.WriteLine("\n====== YOUR ORDER =======");

            if (items.Count == 0)
            {
                Console.WriteLine("Your order is empty.");
            }
            else
            {
                foreach (var item in items)
                {
                    Console.WriteLine($"{item.Name,-25} {item.Price,8:0.00} kr");
                }
            }
            Console.WriteLine("-------------------------");
            Console.WriteLine($"TOTAL: {TotalPrice:0.00} kr");
            Console.WriteLine(IsTakeAway ? "Take away" : "Eat here");
            Console.WriteLine("================================");
        }
    }
}
