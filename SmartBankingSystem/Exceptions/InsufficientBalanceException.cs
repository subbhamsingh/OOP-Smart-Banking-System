namespace SmartBankingSystem.Exceptions
{
    internal class InsufficientBalanceException : Exception
    {
        public override string Message
        {
            get { return "You don't have sufficient balance to do transaction"; }
        }
    }
}
