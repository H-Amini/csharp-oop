using Xunit;

namespace Samples.Encapsulation
{
    public sealed class EncapsulationTests
    {
        [Fact]
        public void Refund_is_atomic()
        {
            var payment = new Payment(100);
            payment.Refund(35);
            Assert.Throws<InvalidOperationException>(() => payment.Refund(66));
            Assert.Equal(65, payment.Remaining);
        }

        [Fact]
        public void Zero_is_rejected()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new Payment(50).Refund(0));
        }
    }
}

namespace Samples.Abstraction
{
    public sealed class AbstractionTests
    {
        [Fact]
        public void Expires_at_boundary()
        {
            var end = DateTimeOffset.UnixEpoch;
            Assert.False(new Session(end).IsActive(new FixedClock(end)));
        }

        [Fact]
        public void Valid_before_expiry()
        {
            var end = DateTimeOffset.UnixEpoch;
            Assert.True(new Session(end).IsActive(new FixedClock(end.AddTicks(-1))));
        }
    }
}

namespace Samples.Inheritance
{
    public sealed class InheritanceTests
    {
        [Fact]
        public void Login_format()
        {
            Assert.Equal("ali | signed in", new LoginEntry("ali").Format());
        }

        [Fact]
        public void Refund_includes_id()
        {
            Assert.Equal("ali | refunded 7", new RefundEntry("ali", "7").Format());
        }
    }
}

namespace Samples.Polymorphism
{
    public sealed class PolymorphismTests
    {
        [Fact]
        public void Mixed_invoice()
        {
            Assert.Equal(38m, Invoice.Total([new Usage(6, 3), new Subscription(20)]));
        }

        [Fact]
        public void Empty_invoice()
        {
            Assert.Equal(0m, Invoice.Total([]));
        }
    }
}
