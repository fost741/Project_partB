using Project_partB.Enums;
namespace Project_partB.Interfaces
{
    public interface IPaymentProcessor
    {
        bool ProcessPayment(PaymentType paymentType, decimal amount);
        void Refund(string transactionId);
    }
}
