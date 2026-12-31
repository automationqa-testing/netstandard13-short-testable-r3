using System;
using System.Collections.Generic;

namespace Ledger.Core
{
    public sealed class Account
    {
        private readonly List<decimal> _entries = new List<decimal>();

        public string Name { get; }

        public Account(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("name is required", nameof(name));
            Name = name;
        }

        public decimal Balance
        {
            get
            {
                decimal total = 0;
                foreach (var e in _entries) total += e;
                return total;
            }
        }

        public void Deposit(decimal amount)
        {
            if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
            _entries.Add(amount);
        }

        public bool TryWithdraw(decimal amount)
        {
            if (amount <= 0) return false;
            if (amount > Balance) return false;
            _entries.Add(-amount);
            return true;
        }

        public int CountEntries(bool onlyDeposits)
        {
            int n = 0;
            foreach (var e in _entries)
            {
                if (onlyDeposits && e < 0) continue;
                n++;
            }
            return n;
        }
    }
}
