namespace MonKey.GCommon.Exceptions
{
    /// <summary>
    /// Thrown when an account cannot be deleted permanently because it has transfers
    /// with other accounts: deleting it would change those accounts too.
    /// </summary>
    public class AccountHasTransfersException : Exception
    {
        public AccountHasTransfersException(int transferCount)
            : base($"The account has {transferCount} transfer(s) with other accounts.")
        {
            TransferCount = transferCount;
        }

        public int TransferCount { get; }
    }
}
