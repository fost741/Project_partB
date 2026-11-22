using Project_partB.Classes;
using Project_partB.Enums;
using Project_partB.Interfaces;
using System.Collections.Specialized;
using System.Data;

namespace Project_partB
{
    internal class CoffeeKioskApp
    {
        static void Main(string[] args)
        {
            string mainMenu = "\n------MENU------\n" +
                  "1. Add new Network\n" +
                  "2. Add new Kiosk to Network\n" +
                  "3. Act with Kiosk (Turn On / Refill Stock)\n" +
                  "4. Customer & Bonuses Menu\n" +
                  "5. Order & Payment Menu\n" +
                  "6. Process Order at Kiosk (Prepare / GetPrepTime / ProcessOrder)\n" +
                  "7. Beverages & Interfaces Menu\n" +
                  "8. Show Daily Revenue (Kiosk / Network)\n" +
                  "0. Exit\n" +
                  "Choose an option: ";

            string orderMenu = "\n---ORDER & PAYMENT---\n" +
                               "1. Add Beverage to Order\n" +
                               "2. Process Payment\n" +
                               "3. Refund Transaction\n" +
                               "4. Complete Order\n" +
                               "5. Show Order Description\n" +
                               "0. Back\n" +
                               "Choose an option: ";

            string customerMenu = "\n---CUSTOMER & BONUSES---\n" +
                                  "1. Create Customer\n" +
                                  "2. Add Bonuses\n" +
                                  "3. Spend Bonuses\n" +
                                  "4. Show Customer Description\n" +
                                  "0. Back\n" +
                                  "Choose an option: ";

            string beverageMenu = "\n---BEVERAGES & INTERFACES---\n" +
                                  "1. Create Beverage\n" +
                                  "2. Prepare & Get Prep Time\n" +
                                  "3. Clone Beverage\n" +
                                  "4. Sort Beverages by Price\n" +
                                  "5. Show Beverage Description\n" +
                                  "0. Back\n" +
                                  "Choose an option: ";

            List<CoffeeNetwork> networks = new List<CoffeeNetwork>();
            List<Customer> customers = new List<Customer>();
            List<Beverage> beverages = DefaultBeverages();
            List<Order> orders = new List<Order>();

            CoffeeNetwork network = null;

            while (true)
            {
                int choice = Menu(mainMenu, 0, 8);

                try
                {
                    switch (choice)
                    {
                        case 1:
                            network = AddItem(networks, () =>
                            {
                                Console.Write("Network name (>=5 characters): ");
                                string name = Console.ReadLine().Trim() ?? "";
                                return new CoffeeNetwork { NetworkName = name };
                            });
                            Console.WriteLine($"Added network: {network.NetworkName}");
                            break;
                        case 2:
                            CoffeeNetwork targetNetwork = network ?? SelectItem("Network", networks, n => n.NetworkName);
                            CoffeeKiosk kiosk = AddItem(targetNetwork.Kiosks, () =>
                            {
                                Console.Write("Kiosk ID (>0): ");
                                int id = int.Parse(Console.ReadLine().Trim() ?? "");

                                Console.Write("Address: ");
                                string address = Console.ReadLine().Trim() ?? "";

                                CoffeeKiosk newKiosk = new CoffeeKiosk
                                {
                                    KioskId = id,
                                    Address = address,
                                    Stock = new IngredientStock()
                                };

                                targetNetwork.AddKiosk(newKiosk);
                                return newKiosk;
                            });
                            Console.WriteLine($"Added kiosk to {targetNetwork.NetworkName} network: {kiosk.GetDescription()}");
                            break;
                        case 3:
                            RunKioskActions(networks);
                            break;
                        case 4:
                            RunCustomerMenu(customerMenu, customers);
                            break;
                        case 5:
                            RunOrderMenu(orderMenu, beverages, orders);
                            break;
                        case 6:
                            Console.WriteLine(ProcessOrderAtKiosk(networks, orders));
                            break;

                        case 7:
                            RunBeverageMenu(beverageMenu, beverages);
                            break;

                        case 8:
                            decimal totalNetworkRevenue = 0m;
                            foreach (CoffeeNetwork netItem in networks)
                            {
                                if (netItem != null)
                                {
                                    decimal netRevenue = netItem.GetTotalDailyRevenue();
                                    totalNetworkRevenue += netRevenue;
                                    Console.WriteLine($"Network '{netItem.NetworkName}' Daily Revenue: {netRevenue:C}");

                                    foreach (CoffeeKiosk kItem in netItem.Kiosks)
                                    {
                                        if (kItem != null)
                                        {
                                            Console.WriteLine($"  - {kItem.GetDescription()} | Revenue: {kItem.GetDailyRevenue():C}");
                                        }
                                    }
                                }
                            }
                            Console.WriteLine($"Total Revenue Across All Networks: {totalNetworkRevenue:C}");
                            break;
                        case 0: return;
                        default: Console.WriteLine("Invalid option."); break;
                    }
                }
                catch { }
            }

        }
        static int Menu(string message, int min, int max)
        {
            int a;
            while (true)
            {
                Console.Write(message);
                if (int.TryParse(Console.ReadLine(), out a) && a >= min && a <= max) return a;
                Console.WriteLine($"Invalid input. Enter number from {min} to {max} ");
            }
        }
        static List<Beverage> DefaultBeverages()
        {
            return new List<Beverage>
            {
                new Beverage { Name = "Espresso", Price = 2.50m, VolumeMl = 50 },
                new Beverage { Name = "Americano", Price = 4.00m, VolumeMl = 250 },
                new Beverage { Name = "Cappuccino", Price = 4.50m, VolumeMl = 250 },
                new Beverage { Name = "Latte", Price = 5.00m, VolumeMl = 250 },
                new Beverage { Name = "Flat White", Price = 4.90m, VolumeMl = 500 },
                new Beverage { Name = "Matcha", Price = 5.50m, VolumeMl = 250 }
            };
        }

        static T AddItem<T>(List<T> list, Func<T> itemCreate)
        {
            T item = itemCreate();
            list.Add(item);
            return item;
        }
        static T SelectItem<T>(string item, List<T> list, Func<T, string> displayText)
        {
            if (list == null || list.Count == 0)
                throw new InvalidOperationException($"No {item} available.");
            Console.WriteLine($"\nSelect {item}\n");
            for (int i = 0; i < list.Count; i++)
            {
                Console.WriteLine($"#{i + 1}. {displayText(list[i])}");
            }
            int choice = Menu("Choose number: ", 1, list.Count);
            return list[choice - 1];
        }

        static void RunBeverageMenu(string beverageMenu, List<Beverage> beverages)
        {
            bool stay = true;
            while (stay)
            {
                int choice = Menu(beverageMenu, 0, 5);
                switch (choice)
                {
                    case 1:
                        var created = CreateBeverage(beverages);
                        Console.WriteLine($"Added beverage: {created.GetDescription()}");
                        break;

                    case 2:
                        var bevPrep = SelectItem("Beverage", beverages, b => b.GetDescription());
                        IRecipePreparable preparable = bevPrep;
                        preparable.Prepare();
                        Console.WriteLine($"Prepared '{bevPrep.Name}' in {preparable.GetPreparationTimeSec()}s.");
                        break;

                    case 3:
                        var bevClone = SelectItem("Beverage", beverages, b => b.GetDescription());
                        var cloned = (Beverage)bevClone.Clone();
                        beverages.Add(cloned);
                        Console.WriteLine($"Cloned '{bevClone.Name}' -> '{cloned.GetDescription()}'");
                        break;

                    case 4:
                        beverages.Sort();
                        Console.WriteLine("Beverages sorted by price:");
                        foreach (var b in beverages)
                            Console.WriteLine($"  - {b.GetDescription()}");
                        break;

                    case 5:
                        var bevDesc = SelectItem("Beverage", beverages, b => b.GetDescription());
                        Console.WriteLine(bevDesc.GetDescription());
                        break;

                    case 0:
                        stay = false;
                        break;
                }
            }
        }

        static Beverage CreateBeverage(List<Beverage> beverages)
        {
            return AddItem(beverages, () =>
            {
                Console.Write("Beverage name (>=3 characters): ");
                string name = Console.ReadLine()?.Trim() ?? "";

                Console.Write("Price (>0): ");
                decimal price = decimal.Parse(Console.ReadLine()?.Trim() ?? "");

                Console.Write("Volume Ml(50/250/500): ");
                int volume = int.Parse(Console.ReadLine()?.Trim() ?? "");

                return new Beverage
                {
                    Name = name,
                    Price = price,
                    VolumeMl = volume
                };
            });
        }

        static void RunKioskActions(List<CoffeeNetwork> list)
        {
            CoffeeNetwork net = SelectItem("Network", list, n => n.NetworkName);
            CoffeeKiosk kiosk = SelectItem("Kiosk", net.Kiosks, k => k.GetDescription());

            string kioskActionsMenu = "\n---KIOSK ACTIONS---\n" +
                                      "1. Turn On Kiosk\n" +
                                      "2. Refill Ingredient Stock\n" +
                                      "3. Check Stock & Deduct Recipe\n" +
                                      "4. Show Kiosk Description\n" +
                                      "0. Back\n" +
                                      "Choose an option: ";
            bool stay = true;
            while (stay)
            {
                int choice = Menu(kioskActionsMenu, 0, 4);
                switch (choice)
                {
                    case 1:
                        kiosk.TurnOn();
                        Console.WriteLine($"Kiosk #{kiosk.KioskId} status: {kiosk.Status}");
                        break;
                    case 2:
                        if (kiosk.Stock == null) kiosk.Stock = new IngredientStock();
                        Console.Write("Ingredient to refill: ");
                        string refillName = Console.ReadLine()?.Trim() ?? "";
                        Console.Write("Amount to add: ");
                        int refillQty = int.Parse(Console.ReadLine() ?? "");
                        kiosk.Stock.RefillStock(refillName, refillQty);
                        Console.WriteLine($"Refilled '{refillName}'. Current stock: {kiosk.Stock.IngredientsMap[refillName]}");
                        break;
                    case 3:
                        if (kiosk.Stock == null)
                            throw new InvalidOperationException("Kiosk stock is not initialized.");
                        Console.Write("Ingredient name to check: ");
                        string checkName = Console.ReadLine()?.Trim() ?? "";
                        Console.Write("Required amount: ");
                        int reqQty = int.Parse(Console.ReadLine() ?? "");
                        bool deducted = kiosk.Stock.CheckAndDeduct(new Dictionary<string, int> { { checkName, reqQty } });
                        Console.WriteLine(deducted ? "Stock checked and deducted." : "Insufficient stock.");
                        break;
                    case 4:
                        Console.WriteLine(kiosk.GetDescription());
                        break;
                    case 0:
                        stay = false; break;
                    default:
                        Console.WriteLine("Ivalid option. Try again.");
                        break;
                }
            }
        }

        static void RunCustomerMenu(string customerMenu, List<Customer> customers)
        {
            bool stay = true;
            while (stay)
            {
                int choice = Menu(customerMenu, 0, 4);
                switch (choice)
                {
                    case 1:
                        var customer = AddItem(customers, () =>
                        {
                            Console.Write("Customer Full name (>=3 characters): ");
                            string fullName = Console.ReadLine()?.Trim() ?? "";

                            Console.Write("Initial bonus balance (>=0): ");
                            decimal bonuses = decimal.Parse(Console.ReadLine()?.Trim() ?? "");

                            return new Customer
                            {
                                FullName = fullName,
                                BonusBalance = bonuses
                            };
                        });
                        Console.WriteLine($"Added new customer [{customer.CustomerId}]: {customer.GetDescription()}");
                        break;

                    case 2:
                        var cAdd = SelectItem("Customer", customers, c => c.GetDescription());
                        Console.Write("Bonuses to add (>0): ");
                        decimal addAmt = decimal.Parse(Console.ReadLine()?.Trim() ?? "");
                        cAdd.AddBonuses(addAmt);
                        Console.WriteLine($"Updated customer: {cAdd.GetDescription()}");
                        break;

                    case 3:
                        var cSpend = SelectItem("Customer", customers, c => c.GetDescription());
                        Console.Write("Bonuses to spend (>0): ");
                        decimal spendAmt = decimal.Parse(Console.ReadLine()?.Trim() ?? "");
                        cSpend.SpendBonuses(spendAmt);
                        Console.WriteLine($"Updated customer: {cSpend.GetDescription()}");
                        break;

                    case 4:
                        var cShow = SelectItem("Customer", customers, c => c.GetDescription());
                        Console.WriteLine(cShow.GetDescription());
                        break;

                    case 0:
                        stay = false;
                        break;
                }
            }
        }

        static void RunOrderMenu(string orderMenu, List<Beverage> beverages, List<Order> orders)
        {
            Order currentOrder = new Order();
            orders.Add(currentOrder);
            Console.WriteLine($"Created new order: {currentOrder.OrderId}");

            bool stay = true;
            while (stay)
            {
                int choice = Menu(orderMenu, 0, 5);
                switch (choice)
                {
                    case 1:
                        var selected = SelectItem("Beverage", beverages, b => b.GetDescription());
                        var copy = (Beverage)selected.Clone();
                        currentOrder.AddItem(copy);
                        Console.WriteLine($"Added {copy.Name}. Total: {currentOrder.TotalPrice:C}");
                        break;

                    case 2:
                        int payChoice = Menu("Payment type (1 - Cash, 2 - Card, 3 - Bonuses): ", 1, 3);
                        PaymentType paymentType = payChoice switch
                        {
                            1 => PaymentType.Cash,
                            2 => PaymentType.Card,
                            3 => PaymentType.Bonuses,
                            _ => throw new ArgumentException("Invalid payment type.")
                        };

                        if (currentOrder.TotalPrice <= 0)
                        {
                            Console.WriteLine("Order total must be greater than 0.");
                            break;
                        }

                        currentOrder.Status = OrderStatus.Paid;
                        Console.WriteLine($"Order {currentOrder.OrderId} paid via {paymentType}.");
                        break;

                    case 3:
                        if (currentOrder.Status != OrderStatus.Paid)
                        {
                            Console.WriteLine($"Order '{currentOrder.OrderId}' cannot be refunded (status: {currentOrder.Status}).");
                            break;
                        }
                        currentOrder.Status = OrderStatus.Canceled;
                        Console.WriteLine($"Refunded {currentOrder.TotalPrice:C} for order '{currentOrder.OrderId}'.");
                        break;

                    case 4:
                        currentOrder.Status = OrderStatus.Completed;
                        Console.WriteLine($"Order '{currentOrder.OrderId}' marked as {currentOrder.Status}.");
                        break;

                    case 5:
                        Console.WriteLine(currentOrder.GetDescription());
                        break;

                    case 0:
                        stay = false;
                        break;
                }
            }
        }

        static string ProcessOrderAtKiosk(List<CoffeeNetwork> networks, List<Order> orders)
        {
            var net = SelectItem("Network", networks, n => n.NetworkName);
            var kiosk = SelectItem("Kiosk", net.Kiosks, k => k.GetDescription());
            var order = SelectItem("Order", orders, o => o.GetDescription());

            if (order.Status != OrderStatus.Paid)
                return $"Order '{order.OrderId}' cannot be processed (current status: {order.Status}).";

            int totalPrepSec = 0;
            foreach (var item in order.Items)
            {
                IRecipePreparable preparable = item;
                preparable.Prepare();
                totalPrepSec += preparable.GetPreparationTimeSec();
            }

            kiosk.ProcessOrder(order);
            return $"Processed order '{order.OrderId}' ({totalPrepSec}s prep). Status: {order.Status}";
        }
    }
}