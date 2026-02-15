using SmartBankingSystem.Exceptions;

namespace SmartBankingSystem.Models
{
    internal class CurrentAccount : Account
    {
        public int OverdraftLimit;

        //constructor
        public CurrentAccount(int _AccountNumber, string _AccountHolderName, int _Balance, int _OverDraftLimit)
             : base(_AccountNumber, _AccountHolderName, _Balance)
        {
            OverdraftLimit = _OverDraftLimit;
        }


        public override void WithDraw(int amount)
        {
           
            if (amount <= BalanceAccess + OverdraftLimit)
            {
                Balance -= amount;
            }
            else
            {
                throw new InsufficientBalanceException();
            }
        }

    }
}
