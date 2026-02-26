namespace W10_CW1.Payment;

public class CardPayment : Payment
{
    public override void Pay(decimal amount)
        => Console.WriteLine($"Paid {amount} by card");
}