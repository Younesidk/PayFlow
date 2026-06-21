using PayFlow.Interfaces;

namespace PayFlow.Strategies;

public class CreditCardPayment : IPaymentStrategy
{
    public void Pay(double amount)
    {
        Console.WriteLine($"Paying {amount} with Credit Card");
    }
}