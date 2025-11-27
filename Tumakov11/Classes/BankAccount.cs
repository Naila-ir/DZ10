using Tumakov11.Enumes;

namespace Tumakov11.Classes
{
    public class BankAccount
    {
        private static int _nextNumber = 1;
        public int Number { get; }
        public decimal Balance { get; private set; }
        public AccountType Type { get; }
        internal BankAccount()
        {
            Number = _nextNumber++;
            Type = AccountType.Savings;
            Balance = 0;
        }
        internal BankAccount(AccountType type)
        {
            Number = _nextNumber++;
            Type = type;
            Balance = 0;
        }
        internal BankAccount(AccountType type, decimal balance)
        {
            Number = _nextNumber++;
            Type = type;
            Balance = balance;
        }
        public void Put(decimal amount)
        {
            if (amount < 0) throw new ArgumentException("amount");
            Balance += amount;
        }
        public bool Take(decimal amount)
        {
            if (amount < 0) return false;
            if (Balance < amount) return false;
            Balance -= amount;
            return true;
        }
        public override string ToString()
        {
            return $"Счет {Number} ({Type}), баланс {Balance}";
        }
    }
}
