namespace SmartBankingSystem.Exceptions
{
    internal class InvalidAmountException : Exception
    {
        public override string Message
        {
            get { return "You entered the wrong amount "; }
        }
    }
}
