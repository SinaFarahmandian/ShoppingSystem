namespace W10_CW1.Payment;

public class CashPayment : Payment
{
    public override void Pay(decimal amount)
        => Console.WriteLine($"Paid {amount} cash");
}