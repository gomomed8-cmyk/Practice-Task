namespace Practice_Task
{
    internal class Program
    {
        static bool ProcessPayment(PaymentMethod paymentMethod,decimal amount)
        {
            return paymentMethod.Charge(amount);
        }
        static void Main(string[] args)
        {
            CreditCard creditCard = new CreditCard(500, 300);
            bool creditResult = ProcessPayment(creditCard, 700);

            Console.WriteLine("Credit Card:");
            Console.WriteLine($"Success: {creditResult}");
            Console.WriteLine($"Remaining Balance: {creditCard.Balance}");
            Console.WriteLine();

            Debit_Card debitCard = new Debit_Card(500);
            bool debitResult = ProcessPayment(debitCard, 700);

            Console.WriteLine("Debit Card:");
            Console.WriteLine($"Success: {debitResult}");
            Console.WriteLine($"Remaining Balance: {debitCard.Balance}");

        }
    }
}
