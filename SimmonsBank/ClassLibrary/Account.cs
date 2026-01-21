using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary
{
    public class Account
    {
        //atributes
        public int AccountNumber { get; private set; }

        public string OwnerName { get; private set; }

        public decimal Balance { get; set; }

        public bool IsActive { get;  set; }

        public DateTime DateOpened { get; private set; }

        //enumerator
        //for account types

        public enum AccountType
        {
            Savings,
            Checking,
            Business
        }

        public AccountType TypeofAccount { get; private set; }
        private List<string> transactionHistory;

        // Methods = Actions like Deposits and Withdraws from a bank!

        public Account()
        {
            AccountNumber = 0;
            OwnerName = "Unknown";
            Balance = 0.0m;
            DateOpened = DateTime.Now;
            TypeofAccount = AccountType.Checking;
            transactionHistory = new List<string>();
        }

        public Account(int accountNumber, string OwnerName, AccountType accountType)
        {
            AccountNumber = AccountNumber;
            OwnerName = OwnerName;
            Balance = 0.0m;
            IsActive = true;
            DateOpened = DateTime.Now;
            TypeofAccount = accountType;
            transactionHistory = new List<string>();
        }

        public virtual void Deposit(decimal amount)
        {
            if (!IsActive || amount <= 0)
            {
                throw new ArgumentException("Error - Deposit amount must be positive or account inactive");
            }
            Balance += amount;
            transactionHistory.Add($"Deposited: {amount:C} on {DateTime.Now}");
        }


        public virtual bool Withdraw(decimal amount)
        {
            if (!IsActive || amount <= 0 || amount > Balance)
            {
                throw new ArgumentException("Error - Withdraw must be positive, less than balance, or account inactive");
            }
            Balance -= amount; 
            transactionHistory.Add($"Withdrew: {amount:C} on {DateTime.Now}");
            return true;
        }

        public decimal GetBalance()
            { 
            return Balance; 
            }

        public List<string> GetTransactionHistory()
            { return transactionHistory; }

        public override string ToString()
        {
            return $"Account Number: {AccountNumber}, Owner: {OwnerName}, Balance: {Balance}, Active: {IsActive}, DateOpened: {DateOpened}, Type: {TypeofAccount}";
        }

        public void CloseAccount()
        {
            IsActive = false;
            transactionHistory.Add($"Account closed on {DateTime.Now}");
        }

        public void CloseAccount(string reason)
        {
            IsActive = false;
            transactionHistory.Add($"Account closed: {reason}");
        }
    }
}
