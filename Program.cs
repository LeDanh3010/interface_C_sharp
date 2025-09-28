using System;

namespace AppPayment
{
    //IPayment is interface define pay method
    interface iPayment
    {
        void pay(double amount);
    }

    class CashPayment : iPayment
    {
        public void pay(double amount)
        {
            Console.WriteLine($"Paid {amount} using cash");
        }
    }
    
    class CardPayment : iPayment
    {
        public void pay(double amount)
        {
            Console.WriteLine($"Paid {amount} using card");
        }
    }
    class Program
    {
        static void ProcessPayment(iPayment payment, double amount)
        {
            payment.pay(amount);
        }
        static void Main(string[] args)
        {
            iPayment cash = new CashPayment();
            iPayment card = new CardPayment();
            ProcessPayment(cash, 500);
            ProcessPayment(card, 400);
        }
    }
}