namespace SmartBankingSystem.Models
{
    internal class SavingAccount : Account

    {
        public float InterestRate;

        // constructor for derived class and passing arguments to base class contructor 
        public SavingAccount(int _AccountNumber, string _AccountHolderName, int _Balance, float _InterestRate)
            : base(_AccountNumber, _AccountHolderName, _Balance)
        {
            InterestRate = _InterestRate;
         
        }

        public float CalculateInterest()
        {
            return (InterestRate * BalanceAccess) / 100;
        }


    }
}
