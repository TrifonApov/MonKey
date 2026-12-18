namespace MonKey.Web.Infrastructure
{
    using Services.Common;

    /// <summary>
    /// Reads the browser's IANA time zone (e.g. "Europe/Sofia") from the "tz" cookie that
    /// site.js sets on every page. Until the cookie exists (the very first page of a new
    /// browser) or when it holds an unknown zone, the default zone is used.
    /// </summary>
    public class UserClock : IUserClock
    {
        public const string CookieName = "tz";

        private const int MaxTimeZoneIdLength = 64;

        // IANA id first (needs ICU, available on current Windows); Windows id as a fallback.
        private static readonly TimeZoneInfo DefaultTimeZone =
            FindTimeZone("Europe/Sofia") ?? FindTimeZone("FLE Standard Time") ?? TimeZoneInfo.Local;

        private readonly Lazy<TimeZoneInfo> timeZone;

        public UserClock(IHttpContextAccessor httpContextAccessor)
        {
            timeZone = new Lazy<TimeZoneInfo>(() =>
            {
                string? id = httpContextAccessor.HttpContext?.Request.Cookies[CookieName];

                return string.IsNullOrWhiteSpace(id) || id.Length > MaxTimeZoneIdLength
                    ? DefaultTimeZone
                    : FindTimeZone(Uri.UnescapeDataString(id)) ?? DefaultTimeZone;
            });
        }

        public TimeZoneInfo TimeZone => timeZone.Value;

        public DateTime Now => TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeZone);

        public DateTime Today => Now.Date;

        private static TimeZoneInfo? FindTimeZone(string id)
        {
            return TimeZoneInfo.TryFindSystemTimeZoneById(id, out TimeZoneInfo? zone) ? zone : null;
        }
    }
}
