namespace Samples.Polymorphism;

public static class Demo
{
    public static void Main()
    {
        ICharge[] charges = [new Subscription(20), new Usage(6, 3)];
        Console.WriteLine($"Total: {Invoice.Total(charges)}");
    }
}

public interface ICharge
{
    decimal Amount { get; }
}

public sealed record Subscription(decimal Amount) : ICharge;

public sealed record Usage(int Units, decimal UnitPrice) : ICharge
{
    public decimal Amount => Units * UnitPrice;
}

public static class Invoice
{
    public static decimal Total(IEnumerable<ICharge> charges) =>
        charges.Sum(charge => charge.Amount);
}
