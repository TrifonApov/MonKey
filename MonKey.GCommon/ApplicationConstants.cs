namespace MonKey.GCommon
{
    public static class ApplicationConstants
    {
        /// <summary>
        /// The default date format.
        /// </summary>
        public const string DefaultDateFormat = "dd/MM/yyyy";

        public const int TransactionPeriodOffsetLimit = 3_000_000;

        public static readonly string[] TransactionPeriods = ["Today", "This Week", "This Month", "This Year"];

        public const string EuroSign = "€";

        public const string DollarSign = "$";

        public const string PoundSign = "£";

        public const string YenSign = "¥";
    }
}
