namespace MonKey.Services.Models.Transaction
{
    using AutoMapper;
    using Data.Models;
    using Services.AutoMapping;

    public class TransactionDto : IMapFrom<Transaction>, IHaveCustomMappings
    {
        public Guid Id { get; set; }

        public Guid AccountId { get; set; }

        public Guid? CategoryId { get; set; }

        public Guid? TransferId { get; set; }

        public TransactionType TransactionType { get; set; }

        public decimal Amount { get; set; }

        public string? Description { get; set; }

        public DateTime DateCreated { get; set; }

        public string AccountName { get; set; } = null!;

        public bool AccountIsArchived { get; set; }

        public string CurrencyCode { get; set; } = null!;

        public string CategoryName { get; set; } = null!;

        public string? CategoryIconUrl { get; set; }

        public void CreateMappings(IProfileExpression configuration)
        {
            configuration
                .CreateMap<Transaction, TransactionDto>()
                .ForMember(dto => dto.AccountName, options => options.MapFrom(transaction => transaction.Account.Name))
                .ForMember(dto => dto.AccountIsArchived, options => options.MapFrom(transaction => transaction.Account.IsDeleted))
                .ForMember(dto => dto.CurrencyCode, options => options.MapFrom(transaction => transaction.Account.Currency.Code))
                .ForMember(dto => dto.CategoryName, options => options.MapFrom(transaction => transaction.Category == null ? string.Empty : transaction.Category.Name))
                .ForMember(dto => dto.CategoryIconUrl, options => options.MapFrom(transaction => transaction.Category == null ? null : transaction.Category.Icon.Url));
        }
    }
}
