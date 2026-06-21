using PayFlow;
using PayFlow.Strategies;

Console.WriteLine("Welcome to my Payment Platform");

var checkout = new Checkout(new CreditCardPayment());
checkout.PaymentProcess(10);

checkout._paymentStrategy = new CryptoPayment();
checkout.PaymentProcess(20);

checkout._paymentStrategy = new PayPalPayment();
checkout.PaymentProcess(30);