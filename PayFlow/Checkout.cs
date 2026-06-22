using PayFlow.Interfaces;

namespace PayFlow;

public class Checkout
{
    public IPaymentStrategy _paymentStrategy { get; set; }

    public Checkout(IPaymentStrategy paymentStrategy)
    {
        _paymentStrategy = paymentStrategy;
    }

    public void PaymentProcess(double amount)
    {
        _paymentStrategy.Pay(amount);
    }
}