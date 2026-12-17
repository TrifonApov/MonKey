namespace MonKey.Web.ViewModels
{
    public class ErrorViewModel
    {
        public int StatusCode { get; set; } = 500;

        public string Title { get; set; } = null!;

        public string Message { get; set; } = null!;

        public string? RequestId { get; set; }

        // Only server errors get a reference number: it helps match a user's
        // report to the logs. For 404 and similar it would just be noise.
        public bool ShowRequestId => StatusCode >= 500 && !string.IsNullOrEmpty(RequestId);
    }
}
