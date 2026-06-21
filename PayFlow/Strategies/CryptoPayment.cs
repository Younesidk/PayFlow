using PayFlow.Interfaces;

namespace PayFlow.Strategies;

public class CryptoPayment : IPaymentStrategy
{
    public void Pay(double amount)
    {
        Console.WriteLine($"Paying {amount} with Crypto");
    }
}