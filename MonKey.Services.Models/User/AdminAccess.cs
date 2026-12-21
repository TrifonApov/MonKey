namespace MonKey.Services.Models.User
{
    public enum AdminAccess
    {
        /// <summary>Not an admin (or locked by another admin).</summary>
        None = 0,

        /// <summary>An admin who has to turn on two-step sign-in first.</summary>
        NeedsTwoFactor = 1,

        Allowed = 2
    }
}
