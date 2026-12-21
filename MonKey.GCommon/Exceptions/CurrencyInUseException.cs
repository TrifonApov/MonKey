namespace MonKey.GCommon.Exceptions
{
    /// <summary>
    /// Thrown when a currency cannot be deleted because accounts (archived ones included) use it.
    /// </summary>
    public class CurrencyInUseException : Exception
    {
    }
}
