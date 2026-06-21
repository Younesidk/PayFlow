using PayFlow.Interfaces;

namespace PayFlow.Strategies;

public class PayPalPayment : IPaymentStrategy
{
    public void Pay(double amount)
    {
        Console.WriteLine($"Paying {amount} with PayPal");
    }
}