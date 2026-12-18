namespace MonKey.Services.Common
{
    /// <summary>
    /// The current date and time in the signed-in user's time zone (from the browser),
    /// not the server's. Use it instead of DateTime.Now / DateTime.Today for anything the
    /// user sees: "today" on the Transactions page, opening balance and adjustment dates.
    /// Values are local wall-clock times (DateTimeKind.Unspecified), like the stored dates.
    /// </summary>
    public interface IUserClock
    {
        DateTime Now { get; }

        DateTime Today { get; }

        TimeZoneInfo TimeZone { get; }
    }
}
