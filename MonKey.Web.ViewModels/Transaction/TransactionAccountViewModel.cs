namespace MonKey.Web.ViewModels.Transaction
{
    using Services.AutoMapping;
    using Services.Models.Transaction;

    public class TransactionAccountViewModel : IMapFrom<TransactionAccountDto>
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = null!;

        public decimal Balance { get; set; }
    }
}
