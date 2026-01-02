using PaymentGateway;

class Program
{
    static void Main()
    {
        PaymentGetaway gateway = new PaymentGetaway();

        Console.WriteLine("Select Payment Method:");
        Console.WriteLine("1. UPI");
        Console.WriteLine("2. Credit Card");

        int choice = int.Parse(Console.ReadLine());
        Console.Write("Enter amount: ");
        decimal amount = decimal.Parse(Console.ReadLine());

        Payment payment;

        if (choice == 1)
            payment = new UPIPayment();
        else
            payment = new CardPayment();

        bool result = gateway.ProcessPayment(payment, amount);

        Console.WriteLine(result ? "Payment Successful ✅" : "Payment Failed ❌");
    }
}
