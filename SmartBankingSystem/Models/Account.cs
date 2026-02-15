using SmartBankingSystem.Exceptions;

namespace SmartBankingSystem.Models
{
    internal class Account
    {
        public int AccountNumber;
        public string? AccountHolderName;
        protected int Balance;
        public string? Type;

        // constructor for making object
        public Account(int _AccountNumber, string _AccountHolderName, int _Balance)
        {
            
            AccountNumber = _AccountNumber;
            AccountHolderName = _AccountHolderName;
            Balance = _Balance;
        }

        // encapsulation , safely accessing Balance using get property(read-only)
        public int BalanceAccess
        {
            get { return Balance; }
        }


        public void Deposit(int amount)
        {

            if (amount > 0)
            {
                Balance += amount;
                transactions.Add($"Deposited {amount}. New Balance: {Balance}");

            }
            else
                throw new InvalidAmountException();

        }


        public virtual void WithDraw(int amount)
        {

            if (amount <= Balance)  // ensures you cannot withdraw more than balance
                                    // no overdraft allowed 
            {
                Balance -= amount;
                transactions.Add($"Withdrawn {amount}. New Balance: {Balance}");

            }
            else
                throw new InsufficientBalanceException();

        }

        public void Transfer(Account target, int amount)
        {
            if (target.AccountNumber == this.AccountNumber)
            {
                throw new TransferToSameAccountException();
            }
            if (amount < 0)
            {
                throw new InvalidAmountException();
            }
            if (amount <= Balance)
            {
                this.Balance -= amount;
                transactions.Add($"Transferred {amount} to Account {target.AccountNumber}. New Balance: {Balance}");
                target.Balance += amount;
                target.transactions.Add($"Received {amount} from Account {this.AccountNumber}. New Balance: {target.Balance}");
            }
            else
            {
                throw new InsufficientBalanceException();
            }
        }

        public void ViewAccountdetails()
        {
            Console.WriteLine("Account Number: " + AccountNumber);
            Console.WriteLine("Account Holder Name: " + AccountHolderName);
            Console.WriteLine("Account Balance: " + BalanceAccess);
        }

        public List<string> transactions=new List<string>();

        public void ViewTransactionDetail()
        {
            if(transactions.Count == 0)
            {
                Console.WriteLine("No transactions yet");
                return;
            }
            foreach(var t in transactions)
            {
                Console.WriteLine(t);
            }
        }


    }
}
