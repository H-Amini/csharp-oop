namespace Samples.Abstraction;

public static class Demo
{
    public static void Main()
    {
        var now = DateTimeOffset.UnixEpoch;
        var session = new Session(now.AddMinutes(5));
        Console.WriteLine($"Active: {session.IsActive(new FixedClock(now.AddMinutes(5)))}");
    }
}

public sealed record Session(DateTimeOffset ExpiresAt)
{
    public bool IsActive(TimeProvider clock) => clock.GetUtcNow() < ExpiresAt;
}

public sealed class FixedClock(DateTimeOffset now) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => now;
}
