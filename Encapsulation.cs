namespace Samples.Encapsulation;

public static class Demo
{
    public static void Main()
    {
        var payment = new Payment(100);
        payment.Refund(35);
        Console.WriteLine($"Remaining: {payment.Remaining}");
    }
}

public sealed class Payment
{
    public int Remaining { get; private set; }

    public Payment(int amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        Remaining = amount;
    }

    public void Refund(int amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        if (amount > Remaining)
            throw new InvalidOperationException("Refund exceeds remaining balance.");

        Remaining -= amount;
    }
}
