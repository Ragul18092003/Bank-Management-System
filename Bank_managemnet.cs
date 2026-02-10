using System;
using System.Collections.Generic;

namespace BankManagementSystem
{
    public interface ITransaction
    {
        void AddTransaction(string message);
        void ShowTransactions();
    }

    public abstract class BankAccount : ITransaction
    {
        public int AccountNumber { get; private set; }
        public string HolderName { get; private set; }

        protected double balance;

        private List<string> transactions = new List<string>();

        public BankAccount(int accNo, string holderName, double initialBalance)
        {
            AccountNumber = accNo;
            HolderName = holderName;
            balance = initialBalance;

            AddTransaction("Account created with Initial Balance: " + initialBalance);
        }

        public double GetBalance()
        {
            return balance;
        }

        public void UpdateHolderName(string newName)
        {
            if (string.IsNullOrWhiteSpace(newName))
            {
                Console.WriteLine("Invalid name.");
                return;
            }

            string oldName = HolderName;
            HolderName = newName;

            AddTransaction("Account holder name changed from " + oldName + " to " + newName);
            Console.WriteLine("Account holder name updated successfully.");
        }

        public void Deposit(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Deposit amount must be greater than 0.");
                return;
            }

            balance += amount;
            AddTransaction("Deposited: " + amount + " | New Balance: " + balance);
            Console.WriteLine("Deposit successful.");
        }

        public virtual void Withdraw(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Withdraw amount must be greater than 0.");
                return;
            }

            if (amount > balance)
            {
                Console.WriteLine("Insufficient balance.");
                return;
            }

            balance -= amount;
            AddTransaction("Withdrawn: " + amount + " | New Balance: " + balance);
            Console.WriteLine("Withdraw successful.");
        }

        public void ShowAccountDetails()
        {
            Console.WriteLine();
            Console.WriteLine("===== ACCOUNT DETAILS =====");
            Console.WriteLine("Account No   : " + AccountNumber);
            Console.WriteLine("Holder Name  : " + HolderName);
            Console.WriteLine("Account Type : " + GetType().Name);
            Console.WriteLine("Balance      : " + balance);
            Console.WriteLine("===========================");
            Console.WriteLine();
        }

        public abstract void CalculateInterest();

        public void AddTransaction(string message)
        {
            transactions.Add(DateTime.Now + " - " + message);
        }

        public void ShowTransactions()
        {
            Console.WriteLine();
            Console.WriteLine("===== TRANSACTION HISTORY =====");

            if (transactions.Count == 0)
            {
                Console.WriteLine("No transactions found.");
            }
            else
            {
                foreach (var t in transactions)
                {
                    Console.WriteLine(t);
                }
            }

            Console.WriteLine("================================");
            Console.WriteLine();
        }
    }

    public class SavingsAccount : BankAccount
    {
        private const double InterestRate = 0.04;
        private const double MinimumBalance = 500;

        public SavingsAccount(int accNo, string holderName, double initialBalance)
            : base(accNo, holderName, initialBalance)
        {
        }

        public override void Withdraw(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Withdraw amount must be greater than 0.");
                return;
            }

            if (balance - amount < MinimumBalance)
            {
                Console.WriteLine("Withdrawal denied. Savings account must maintain minimum balance: " + MinimumBalance);
                return;
            }

            balance -= amount;
            AddTransaction("Withdrawn: " + amount + " | New Balance: " + balance);
            Console.WriteLine("Withdraw successful.");
        }

        public override void CalculateInterest()
        {
            double interest = balance * InterestRate;
            balance += interest;
            AddTransaction("Interest Added: " + interest + " | New Balance: " + balance);
            Console.WriteLine("Savings interest added: " + interest);
        }
    }

    public class CurrentAccount : BankAccount
    {
        private const double InterestRate = 0.01;
        private const double OverdraftLimit = 2000;

        public CurrentAccount(int accNo, string holderName, double initialBalance)
            : base(accNo, holderName, initialBalance)
        {
        }

        public override void Withdraw(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Withdraw amount must be greater than 0.");
                return;
            }

            if (amount > balance + OverdraftLimit)
            {
                Console.WriteLine("Withdrawal denied. Overdraft limit is " + OverdraftLimit);
                return;
            }

            balance -= amount;
            AddTransaction("Withdrawn: " + amount + " | New Balance: " + balance);
            Console.WriteLine("Withdraw successful.");
        }

        public override void CalculateInterest()
        {
            double interest = balance * InterestRate;
            balance += interest;
            AddTransaction("Interest Added: " + interest + " | New Balance: " + balance);
            Console.WriteLine("Current interest added: " + interest);
        }
    }

    public class Bank
    {
        private Dictionary<int, BankAccount> accounts = new Dictionary<int, BankAccount>();

        public void CreateAccount()
        {
            int accNo = ReadInt("Enter Account Number: ");

            if (accounts.ContainsKey(accNo))
            {
                Console.WriteLine("Account number already exists.");
                return;
            }

            Console.Write("Enter Holder Name: ");
            string name = Console.ReadLine();

            double initialBalance = ReadDouble("Enter Initial Balance: ");

            Console.WriteLine("Choose Account Type: 1. Savings  2. Current");
            int type = ReadInt("Enter option: ");

            BankAccount account;

            if (type == 1)
                account = new SavingsAccount(accNo, name, initialBalance);
            else
                account = new CurrentAccount(accNo, name, initialBalance);

            accounts.Add(accNo, account);
            Console.WriteLine("Account created successfully.");
        }

        public BankAccount GetAccount(int accNo)
        {
            if (accounts.ContainsKey(accNo))
                return accounts[accNo];

            return null;
        }

        public void CloseAccount()
        {
            int accNo = ReadInt("Enter Account Number to close: ");

            if (!accounts.ContainsKey(accNo))
            {
                Console.WriteLine("Account not found.");
                return;
            }

            accounts.Remove(accNo);
            Console.WriteLine("Account closed successfully.");
        }

        public void UpdateAccountName()
        {
            int accNo = ReadInt("Enter Account Number: ");
            BankAccount account = GetAccount(accNo);

            if (account == null)
            {
                Console.WriteLine("Account not found.");
                return;
            }

            Console.Write("Enter New Holder Name: ");
            string newName = Console.ReadLine();

            account.UpdateHolderName(newName);
        }

        public void DisplayAllAccounts()
        {
            Console.WriteLine();
            Console.WriteLine("===== ALL ACCOUNTS =====");

            if (accounts.Count == 0)
            {
                Console.WriteLine("No accounts available.");
            }
            else
            {
                foreach (var acc in accounts.Values)
                {
                    Console.WriteLine(acc.AccountNumber + " | " + acc.HolderName + " | " + acc.GetType().Name + " | Balance: " + acc.GetBalance());
                }
            }

            Console.WriteLine("========================");
            Console.WriteLine();
        }

        public void TransferMoney(int fromAcc, int toAcc, double amount)
        {
            BankAccount sender = GetAccount(fromAcc);
            BankAccount receiver = GetAccount(toAcc);

            if (sender == null || receiver == null)
            {
                Console.WriteLine("Invalid account number(s).");
                return;
            }

            if (amount <= 0)
            {
                Console.WriteLine("Transfer amount must be greater than 0.");
                return;
            }

            double senderBalanceBefore = sender.GetBalance();

            sender.Withdraw(amount);

            if (sender.GetBalance() == senderBalanceBefore)
            {
                Console.WriteLine("Transfer failed.");
                return;
            }

            receiver.Deposit(amount);

            sender.AddTransaction("Transferred " + amount + " to Account " + toAcc);
            receiver.AddTransaction("Received " + amount + " from Account " + fromAcc);

            Console.WriteLine("Transfer successful.");
        }

        public int ReadInt(string message)
        {
            while (true)
            {
                Console.Write(message);
                if (int.TryParse(Console.ReadLine(), out int value))
                    return value;

                Console.WriteLine("Invalid input. Please enter a number.");
            }
        }

        public double ReadDouble(string message)
        {
            while (true)
            {
                Console.Write(message);
                if (double.TryParse(Console.ReadLine(), out double value))
                    return value;

                Console.WriteLine("Invalid input. Please enter a valid amount.");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Bank bank = new Bank();
            int choice;

            while (true)
            {
                Console.WriteLine("====== BANK MANAGEMENT SYSTEM ======");
                Console.WriteLine("1. Create Account");
                Console.WriteLine("2. Deposit");
                Console.WriteLine("3. Withdraw");
                Console.WriteLine("4. Check Balance");
                Console.WriteLine("5. View Account Details");
                Console.WriteLine("6. Calculate Interest");
                Console.WriteLine("7. Transaction History");
                Console.WriteLine("8. Transfer Money");
                Console.WriteLine("9. Update Account Holder Name");
                Console.WriteLine("10. Close Account");
                Console.WriteLine("11. Display All Accounts");
                Console.WriteLine("12. Exit");
                Console.WriteLine("====================================");

                choice = bank.ReadInt("Enter your choice: ");

                if (choice == 12)
                {
                    Console.WriteLine("Thank you for using Bank Management System.");
                    break;
                }

                switch (choice)
                {
                    case 1:
                        bank.CreateAccount();
                        break;

                    case 2:
                        {
                            int acc = bank.ReadInt("Enter Account Number: ");
                            var account = bank.GetAccount(acc);
                            if (account == null)
                            {
                                Console.WriteLine("Account not found.");
                                break;
                            }

                            double amt = bank.ReadDouble("Enter Deposit Amount: ");
                            account.Deposit(amt);
                            break;
                        }

                    case 3:
                        {
                            int acc = bank.ReadInt("Enter Account Number: ");
                            var account = bank.GetAccount(acc);
                            if (account == null)
                            {
                                Console.WriteLine("Account not found.");
                                break;
                            }

                            double amt = bank.ReadDouble("Enter Withdraw Amount: ");
                            account.Withdraw(amt);
                            break;
                        }

                    case 4:
                        {
                            int acc = bank.ReadInt("Enter Account Number: ");
                            var account = bank.GetAccount(acc);
                            if (account == null)
                            {
                                Console.WriteLine("Account not found.");
                                break;
                            }

                            Console.WriteLine("Current Balance: " + account.GetBalance());
                            break;
                        }

                    case 5:
                        {
                            int acc = bank.ReadInt("Enter Account Number: ");
                            var account = bank.GetAccount(acc);
                            if (account == null)
                            {
                                Console.WriteLine("Account not found.");
                                break;
                            }

                            account.ShowAccountDetails();
                            break;
                        }

                    case 6:
                        {
                            int acc = bank.ReadInt("Enter Account Number: ");
                            var account = bank.GetAccount(acc);
                            if (account == null)
                            {
                                Console.WriteLine("Account not found.");
                                break;
                            }

                            account.CalculateInterest();
                            break;
                        }

                    case 7:
                        {
                            int acc = bank.ReadInt("Enter Account Number: ");
                            var account = bank.GetAccount(acc);
                            if (account == null)
                            {
                                Console.WriteLine("Account not found.");
                                break;
                            }

                            account.ShowTransactions();
                            break;
                        }

                    case 8:
                        {
                            int fromAcc = bank.ReadInt("Enter From Account Number: ");
                            int toAcc = bank.ReadInt("Enter To Account Number: ");
                            double amt = bank.ReadDouble("Enter Amount to Transfer: ");

                            bank.TransferMoney(fromAcc, toAcc, amt);
                            break;
                        }

                    case 9:
                        bank.UpdateAccountName();
                        break;

                    case 10:
                        bank.CloseAccount();
                        break;

                    case 11:
                        bank.DisplayAllAccounts();
                        break;

                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }

                Console.WriteLine();
            }
        }
    }
}
