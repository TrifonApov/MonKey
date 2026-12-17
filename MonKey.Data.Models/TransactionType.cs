namespace MonKey.Data.Models
{
    public enum TransactionType
    {
        Income = 1,
        Outcome = 2,
        Transfer = 3,

        // Opening balance or a manual balance correction. Has no category and is
        // not income or spending, so statistics leave it out.
        Adjustment = 4
    }
}
