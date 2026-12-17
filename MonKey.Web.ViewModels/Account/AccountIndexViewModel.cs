namespace MonKey.Web.ViewModels.Account
{
    public class AccountIndexViewModel
    {
        public IEnumerable<AccountViewModel> Accounts { get; set; } = [];

        public IEnumerable<AccountViewModel> ArchivedAccounts { get; set; } = [];
    }
}
