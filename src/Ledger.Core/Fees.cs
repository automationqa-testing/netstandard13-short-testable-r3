namespace Ledger.Core
{
    public static class Fees
    {
        public static decimal For(decimal amount)
        {
            if (amount < 100) return 0m;
            if (amount < 1000) return amount * 0.01m;
            return amount * 0.02m + 5m;
        }

        public static string Tier(decimal balance)
        {
            switch ((int)(balance / 1000))
            {
                case 0: return "basic";
                case 1: return "silver";
                default: return "gold";
            }
        }
    }
}
