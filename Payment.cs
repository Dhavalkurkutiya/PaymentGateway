using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentGateway
{
    abstract class Payment
    {

        // Note: No default false 
        public abstract bool Pay(decimal amount);

    }

    class UPIPayment : Payment
    {
        public override bool Pay(decimal amount)
        {
            Console.WriteLine($"Processing UPI payment of amount: {amount}");
            return true;
        }
    }

    class CardPayment : Payment
    {
        public override bool Pay(decimal amount)
        {
            if(amount > 5000)
            {
                Console.WriteLine("Card payment failed: Amount exceeds limit.");
                return false;
            }
            return true;
        }
    }

    class PaymentGetaway
    {
        public bool ProcessPayment(Payment paymentMethod, decimal amount)
        {
            Console.WriteLine("Initiating payment process...");
            return paymentMethod.Pay(amount);
        }
    }
}
