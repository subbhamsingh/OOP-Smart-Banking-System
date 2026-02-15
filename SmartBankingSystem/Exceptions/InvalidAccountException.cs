namespace SmartBankingSystem.Exceptions
{
    internal class InvalidAccountException : Exception
    {
        public override string Message
        {
            get { return "This account is invalid "; }
        }
    }
}
