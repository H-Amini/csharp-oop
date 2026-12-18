namespace Samples.Inheritance;

public static class Demo
{
    public static void Main()
    {
        Console.WriteLine(new RefundEntry("sara", "P42").Format());
    }
}

public abstract class AuditEntry(string actor)
{
    protected abstract string Action { get; }
    public string Format() => $"{actor} | {Action}";
}

public sealed class LoginEntry(string actor) : AuditEntry(actor)
{
    protected override string Action => "signed in";
}

public sealed class RefundEntry(string actor, string paymentId) : AuditEntry(actor)
{
    protected override string Action => $"refunded {paymentId}";
}
