using Tumakov12.Enumes;

namespace Tumakov12.Classes
{
    public class BankAccount
    {
        public int Number { get; }
        public decimal Balance { get; }
        public BankAccountType Type { get; }
        public BankAccount(int number, decimal balance, BankAccountType type)
        {
            Number = number;
            Balance = balance;
            Type = type;
        }
        public override string ToString()
        {
            return $"Счет {Number} ({Type}), баланс {Balance}";
        }
        public override bool Equals(object? obj)
        {
            if (obj is not BankAccount other) return false;
            return Number == other.Number && Balance == other.Balance && Type == other.Type;
        }
        public override int GetHashCode()
        {
            return HashCode.Combine(Number, Balance, Type);
        }
        public static bool operator ==(BankAccount left, BankAccount right)
        {
            if (ReferenceEquals(left, right)) return true;
            if (left is null || right is null) return false;
            return left.Equals(right);
        }
        public static bool operator !=(BankAccount left, BankAccount right)
        {
            return !(left == right);
        }
    }
}