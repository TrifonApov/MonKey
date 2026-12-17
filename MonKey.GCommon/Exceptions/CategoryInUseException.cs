namespace MonKey.GCommon.Exceptions
{
    /// <summary>
    /// Thrown when a category cannot be deleted because transactions still use it.
    /// </summary>
    public class CategoryInUseException : Exception
    {
        public CategoryInUseException(int transactionCount)
            : base($"The category is used by {transactionCount} transaction(s).")
        {
            TransactionCount = transactionCount;
        }

        public int TransactionCount { get; }
    }
}
