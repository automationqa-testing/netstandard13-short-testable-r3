using System;
using Ledger.Core;
using Xunit;

namespace Ledger.Core.Tests
{
    public class AccountTests
    {
        [Fact]
        public void Deposit_increases_balance()
        {
            var a = new Account("a");
            a.Deposit(50m);
            a.Deposit(25m);
            Assert.Equal(75m, a.Balance);
        }

        [Fact]
        public void Withdraw_more_than_balance_is_refused()
        {
            var a = new Account("a");
            a.Deposit(10m);
            Assert.False(a.TryWithdraw(11m));
            Assert.True(a.TryWithdraw(10m));
            Assert.Equal(0m, a.Balance);
        }

        [Fact]
        public void Invalid_inputs_are_rejected()
        {
            Assert.Throws<ArgumentException>(() => new Account(" "));
            Assert.Throws<ArgumentOutOfRangeException>(() => new Account("a").Deposit(0m));
        }

        [Fact]
        public void CountEntries_can_skip_withdrawals()
        {
            var a = new Account("a");
            a.Deposit(100m);
            a.TryWithdraw(40m);
            Assert.Equal(2, a.CountEntries(false));
            Assert.Equal(1, a.CountEntries(true));
        }

        [Theory]
        [InlineData(50, 0)]
        [InlineData(200, 2)]
        [InlineData(2000, 45)]
        public void Fees_follow_the_tiers(int amount, int fee)
        {
            Assert.Equal((decimal)fee, Fees.For(amount));
        }

        [Theory]
        [InlineData(10, "basic")]
        [InlineData(1500, "silver")]
        [InlineData(9000, "gold")]
        public void Tier_by_balance(int balance, string tier)
        {
            Assert.Equal(tier, Fees.Tier(balance));
        }
    }
}
