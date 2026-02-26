namespace W10_CW1.Payment;

public class OnlinePayment : Payment
{
    public override void Pay(decimal amount)
        => Console.WriteLine($"Paid {amount} online");
}