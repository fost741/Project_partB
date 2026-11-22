using System.Collections.Generic;
using Project_partB.Enums;
using Project_partB.Interfaces;

namespace Project_partB.Classes
{
    public class Order : BaseClass, IPaymentProcessor, IComparable<Order>
    {
        private static int nextOrder = 1;
        private string lastTransactionId;
        private decimal lastPaidAmount;
        private string orderId;
        private decimal totalPrice;

        public Order()
        {
            OrderId = $"ORD-{nextOrder++:D4}";
        }

        public bool ProcessPayment(PaymentType paymentType, decimal amount)
        {
            if (Items.Count == 0 || TotalPrice <= 0m)
                throw new InvalidOperationException("Cannot pay order with no items.");
            if (Status != OrderStatus.Waiting)
                throw new InvalidOperationException("Order is not waiting for payment.");
            if (amount < TotalPrice)
                throw new ArgumentOutOfRangeException(nameof(amount), "Payment amount is less than order total price.");
            lastPaidAmount = TotalPrice;
            lastTransactionId = $"TRS-{OrderId}-{DateTime.UtcNow.Ticks}";
            Status = OrderStatus.Paid;

            return true;
        }

        public void Refund(string transactionId)
        {
            if (string.IsNullOrEmpty(transactionId))
                throw new InvalidCastException("Transaction ID cannot be null or empty.");
            if (lastTransactionId == null || lastTransactionId != transactionId)
                throw new InvalidCastException("Transaction ID does not match a paid transaction for this order.\"");

            lastTransactionId = null;
            lastPaidAmount = 0m;
            Status = OrderStatus.Canceled;
        }

        public int CompareTo(Order other)
        {
            if (other == null) return 1;
            return TotalPrice.CompareTo(other.TotalPrice);
        }

        public override string Identifier
        {
            get => OrderId;
            set => OrderId = value;
        }
        public string OrderId
        {
            get => orderId;
            set 
            {
                if (string.IsNullOrEmpty(value) || value.Trim().Length < 3 || value.Contains(" "))
                    throw new ArgumentException("Invalid order ID. It cannot be null, empty, or contain spaces.");
                orderId = value;
            }
        }

        public List<Beverage> Items { get; set; } = new List<Beverage>();
        public decimal TotalPrice
        {
            get => totalPrice;
            set
            {
                if (value <= 0m)
                    throw new ArgumentException("Total price must be a positive value.");
                totalPrice = value;
            }
        }
        public OrderStatus Status { get; set; } = OrderStatus.Waiting;
      

        public void AddItem(Beverage beverage)
        {
            if (beverage == null) 
                throw new ArgumentNullException(nameof(beverage), "Beverage cannot be null.");
            if(string.IsNullOrEmpty(beverage.Name))
                throw new ArgumentException("Beverage name cannot be null or empty.");
            if(beverage.Price <= 0m)
                throw new ArgumentException("Beverage price must be a positive value.");
            if(Status != OrderStatus.Waiting)
                throw new ArgumentException("Cannot add items to a completed, processed or cancelled order.");
            Items.Add(beverage);
            totalPrice += beverage.Price;
        }

        public void CompleteOrder()
        {
            if(Items.Count == 0 || totalPrice == 0m)
                throw new InvalidOperationException("Cannot complete an order with no items or zero total price.");
            if(Status != OrderStatus.Paid && Status != OrderStatus.Ready)
                throw new ArgumentException("Cannot complete an order that is not paid or ready.");
            Status = OrderStatus.Completed;
        }

        public override string GetDescription()
        {
            return $"OrderId: {OrderId}, TotalPrice: {TotalPrice}, Status: {Status}, ItemsCount: {Items.Count}";
        }
    }
}
