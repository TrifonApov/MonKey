namespace MonKey.GCommon.Exceptions
{
    /// <summary>
    /// Thrown when someone tries to lock an admin account (their own included).
    /// </summary>
    public class AdminCannotBeLockedException : Exception
    {
    }
}
