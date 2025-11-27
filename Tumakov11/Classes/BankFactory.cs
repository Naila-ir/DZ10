using System.Collections;
using Tumakov11.Enumes;

namespace Tumakov11.Classes
{
    public class BankFactory
    {
        private static readonly Hashtable Accounts = new Hashtable();
        private BankFactory()
        {
        }
        public static int CreateAccount()
        {
            return AddAccount(new BankAccount());
        }
        public static int CreateAccount(AccountType type)
        {
            return AddAccount(new BankAccount(type));
        }
        public static int CreateAccount(AccountType type, decimal balance)
        {
            return AddAccount(new BankAccount(type, balance));
        }
        private static int AddAccount(BankAccount account)
        {
            Accounts[account.Number] = account;
            return account.Number;
        }
        public static bool CloseAccount(int number)
        {
            if (Accounts.ContainsKey(number))
            {
                Accounts.Remove(number);
                return true;
            }
            return false;
        }
        public static BankAccount? GetAccount(int number)
        {
            return Accounts[number] as BankAccount;
        }
    }
}