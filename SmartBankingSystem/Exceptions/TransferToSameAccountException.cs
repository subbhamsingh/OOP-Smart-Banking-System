namespace SmartBankingSystem.Exceptions
{
    internal class TransferToSameAccountException : Exception
    {
        public override string Message
        {
            get { return "Transferring to same account is not possible , invalid operation"; }
        }
    }
}
