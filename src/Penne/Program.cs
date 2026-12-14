using System;
using System.Collections.Generic;
using System.Linq;

namespace Penne
{
    class Program
    {
        private static readonly List<FoodItem> menu =
            new List<FoodItem>
            {
                new FoodItem(1, "Bara spagetti", 60m),
                new FoodItem(2, "Mac&Cheese", 80m),
                new FoodItem(3, "Makaroner med ketchup", 50m),
                new FoodItem(4, "Ravioli", 80m)
            };

        private static readonly PaymentProcessor paymentProcessor = new PaymentProcessor();

        static void Main()
        {
            Order currentOrder = new Order();
            bool ordering = true;

            Console.WriteLine("Welcome! Is this order for take away? (y/n)");
            string takeAwayInput = Console.ReadLine()?.Trim().ToLower();
            currentOrder.IsTakeAway = (takeAwayInput == "y" || takeAwayInput == "yes");

            while (ordering)
            {
                Console.WriteLine("\n--- MENU ---");
                foreach (var item in menu)
                {
                    Console.WriteLine($"{item.Id}. {item.Name,-25} {item.Price:0.00} kr");
                }
                Console.WriteLine("5. View order");
                Console.WriteLine("6. Remove last item");
                Console.WriteLine("7. Checkout and pay");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine();

                if (int.TryParse(choice, out int option))
                {
                    if (option >= 1 && option <= menu.Count)
                    {
                        FoodItem selected = menu.First(m => m.Id == option);
                        currentOrder.AddItem(selected);
                    }
                    else if (option == 5)
                    {
                        currentOrder.ShowOrder();
                    }
                    else if (option == 6)
                    {
                        currentOrder.RemoveLastItem();
                        Console.WriteLine("Last item removed.");
                    }
                    else if (option == 7)
                    {
                        currentOrder.ShowOrder();
                        if (currentOrder.TotalPrice > 0)
                        {
                            if (paymentProcessor.PayWithCash())
                            {
                                Console.WriteLine("Thank you for your order!");
                                ordering = false;
                            }
                        }
                        else
                        {
                            Console.WriteLine("Cannot checkout with an empty order.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Invalid option. Try again.");
                    }
                }
                else
                {
                    Console.WriteLine("Please enter a valid number.");
                }
            }
        }
    }
}
