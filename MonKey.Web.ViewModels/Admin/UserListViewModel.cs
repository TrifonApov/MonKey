namespace MonKey.Web.ViewModels.Admin
{
    public class UserListViewModel
    {
        public string? Search { get; set; }

        public int PageNumber { get; set; }

        public int TotalPages { get; set; }

        public int TotalCount { get; set; }

        public IEnumerable<UserListItemViewModel> Users { get; set; } = [];
    }
}
