using Project_partB.Enums;
using System.Threading.Tasks.Sources;
using System.Linq;

namespace Project_partB.Classes
{
    public class CoffeeKiosk : BaseClass
    {
        private int kioskId;
        private string adress;

        public override string Identifier
        {
            get => KioskId.ToString();
            set => KioskId = int.Parse(value);
        }
        public int KioskId
        {
            get => kioskId;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Invalid kiosk ID. It must be a positive integer.");
                kioskId = value;
            }
        }
        public string Address
        {
            get => adress;
            set
            {
                if (string.IsNullOrEmpty(value) || value.Trim().Length < 5 || !value.Any(char.IsDigit))
                    throw new ArgumentException("Invalid address. It must be at least 5 characters long.");
                adress = value;
            }
        }
        public IngredientStock Stock { get; set; }
        public List<Order> CompletedOrders { get; } = new List<Order>();
        public KioskStatus Status { get; set; } = KioskStatus.Offline;

        public void TurnOn()
        {
            if(Stock == null || Status == KioskStatus.OutOfIngredients)
                throw new InvalidOperationException("Cannot turn on the kiosk without a initialized stock.");
            if(Status == KioskStatus.Manintenance)
                throw new InvalidOperationException("Cannot turn on the kiosk in maintenance mode.");
            if(Status == KioskStatus.Active)
                throw new InvalidOperationException("Kiosk is already active.");
            Status = KioskStatus.Active;
        }

        public void ProcessOrder(Order order)
        {
            if (Status != KioskStatus.Active)
                throw new InvalidOperationException("Cannot process the order while kiosk is not active.");
            if (order == null)
                throw new InvalidOperationException("Cannot process operation. Order is empty.");
            if (order.Items == null || order.Items.Count == 0)
                throw new InvalidOperationException("Order contains no items.");
            if (string.IsNullOrEmpty(order.OrderId))
                throw new ArgumentException("Cannot process order without order ID.");
            if (order.Status != OrderStatus.Paid)
                throw new ArgumentException("Cannot process order that is not paid.");

            foreach(var beverage in order.Items)
            {
                if(beverage.Recipe != null)
                {
                    bool success = Stock.CheckAndDeduct(beverage.Recipe);
                    if (!success)
                    {
                        Status = KioskStatus.OutOfIngredients;
                        throw new ArgumentOutOfRangeException("Not enough ingredients to process the order.");
                    }
                }
            }
            order.CompleteOrder();
            CompletedOrders.Add(order);

        }
        public decimal GetDailyRevenue()
        {
            decimal revenue = 0m;
            foreach (var order in CompletedOrders)
            {
                if (order != null && order.Status == OrderStatus.Completed)
                {
                    revenue += order.TotalPrice;
                }
            }
            return revenue;
        }
        public override string GetDescription()
        {
            return $"KioskID: #{KioskId}, Adress: {adress}, Status: {Status}";
        }
    }
}
