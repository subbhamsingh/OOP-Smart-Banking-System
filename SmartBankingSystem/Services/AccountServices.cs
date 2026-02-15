using SmartBankingSystem.Exceptions;
using SmartBankingSystem.Models;

namespace SmartBankingSystem.Services
{
    internal class AccountServices
    {
         List<Account> accounts = new List<Account>();


        public void CreateAccount(string Type, int AccountNo, string AccountHolderName, int Balance,
                                     float Interest, int OverDraftLimit)
            {
            Account? acc=null;

            if (Type == "Saving")
            {
                acc = new SavingAccount(AccountNo, AccountHolderName, Balance, Interest);
            }
            else if (Type == "Current")
            {
                acc = new CurrentAccount(AccountNo, AccountHolderName, Balance, OverDraftLimit);
            }
            else
            {
                Console.WriteLine("Invalid type choosen");
                return;
            }

            accounts.Add(acc);
        }

        public Account FindAccount(int AccountNo)
        {
            Account? FindAcc = null;
            foreach (var account in accounts)
            {
                if (account.AccountNumber == AccountNo)
                {
                    FindAcc = account;

                    break;
                }

            }
            if (FindAcc != null)
            {
                return FindAcc;
            }
            else
                throw new InvalidAccountException();
        }


        public void DepositService(int AccountNo, int amount)
        {
            Account acc = FindAccount(AccountNo);
            acc.Deposit(amount);
        }

        public void WithdrawService(int AccountNo, int amount)
        {
            Account acc = FindAccount(AccountNo);
            acc.WithDraw(amount);
        }

        public void TransferService(int SourceAcc, int TargetAcc, int amount)
        {
            Account acc1 = FindAccount(SourceAcc);
            Account acc2 = FindAccount(TargetAcc);
            acc1.Transfer(acc2, amount);
        }

        public void ViewAccountService(int AccountNo)
        {
            Account acc = FindAccount(AccountNo);
            acc.ViewAccountdetails();
        }

        public void ViewTransactionService(int AccountNo)
        {
            Account acc = FindAccount(AccountNo);
            acc.ViewTransactionDetail();

        }



    }
}
