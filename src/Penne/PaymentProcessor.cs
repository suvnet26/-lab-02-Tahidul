using System;
 namespace Penne
{
    public class PaymentProcessor
    {
        public bool PayWithCash()
        {
            Console.WriteLine("Cash payment accepted.");
            return true;
        }
    }
}
